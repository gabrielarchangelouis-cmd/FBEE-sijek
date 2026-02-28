using System.Collections.Concurrent;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using SIJEK.Api.DTOs;
using SIJEK.Api.Enums;

public interface IMobileMoneyService
{
    Task<MobileMoneyInitiationResult> InitiateAsync(
        PaymentMethod provider,
        CreateExternalPaymentDto dto,
        string localReference,
        CancellationToken cancellationToken = default);
}

public class MobileMoneyInitiationResult
{
    public bool IsSuccess { get; set; }
    public string Code { get; set; } = "500";
    public string Message { get; set; } = "Payment initiation failed.";
    public string? ExternalReference { get; set; }
    public string? PaymentUrl { get; set; }
}

public class MobileMoneyService : IMobileMoneyService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly MobileMoneyOptions _options;
    private readonly ILogger<MobileMoneyService> _logger;

    private readonly ConcurrentDictionary<string, CachedToken> _tokenCache = new();

    public MobileMoneyService(
        IHttpClientFactory httpClientFactory,
        IOptions<MobileMoneyOptions> options,
        ILogger<MobileMoneyService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<MobileMoneyInitiationResult> InitiateAsync(
        PaymentMethod provider,
        CreateExternalPaymentDto dto,
        string localReference,
        CancellationToken cancellationToken = default)
    {
        var providerName = provider == PaymentMethod.Moncash ? "moncash" : "natcash";
        var providerOptions = provider == PaymentMethod.Moncash ? _options.Moncash : _options.NatCash;

        if (!providerOptions.Enabled)
        {
            return new MobileMoneyInitiationResult
            {
                Code = "CFG_DISABLED",
                Message = $"{providerName.ToUpperInvariant()} integration is disabled."
            };
        }

        if (string.IsNullOrWhiteSpace(providerOptions.BaseUrl) || string.IsNullOrWhiteSpace(providerOptions.InitiatePath))
        {
            return new MobileMoneyInitiationResult
            {
                Code = "CFG_INVALID",
                Message = $"{providerName.ToUpperInvariant()} configuration is incomplete."
            };
        }

        var callbackUrl = BuildCallbackUrl(providerOptions, providerName);

        var payload = new Dictionary<string, object?>
        {
            [providerOptions.FieldMap.Reference] = localReference,
            [providerOptions.FieldMap.Amount] = dto.Amount,
            [providerOptions.FieldMap.PhoneNumber] = dto.PhoneNumber,
            [providerOptions.FieldMap.ClientCode] = dto.ClientCode,
            [providerOptions.FieldMap.ClientName] = dto.ClientName,
            [providerOptions.FieldMap.MerchantId] = providerOptions.MerchantId,
            [providerOptions.FieldMap.CallbackUrl] = callbackUrl
        };

        var requestUri = BuildRequestUri(providerOptions.BaseUrl, providerOptions.InitiatePath);
        var request = new HttpRequestMessage(HttpMethod.Post, requestUri)
        {
            Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
        };

        var bearerToken = await ResolveBearerTokenAsync(providerName, providerOptions, cancellationToken);
        if (!string.IsNullOrWhiteSpace(bearerToken))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue(providerOptions.TokenType, bearerToken);
        }

        if (!string.IsNullOrWhiteSpace(providerOptions.ApiKey))
        {
            request.Headers.TryAddWithoutValidation(providerOptions.ApiKeyHeaderName, providerOptions.ApiKey);
        }

        if (!string.IsNullOrWhiteSpace(providerOptions.ApiSecret))
        {
            request.Headers.TryAddWithoutValidation(providerOptions.ApiSecretHeaderName, providerOptions.ApiSecret);
        }

        using var response = await _httpClientFactory.CreateClient("MobileMoney").SendAsync(request, cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning(
                "Mobile money initiation failed for {Provider}. Status: {Status}. Body: {Body}",
                providerName,
                (int)response.StatusCode,
                responseBody);

            return new MobileMoneyInitiationResult
            {
                Code = ((int)response.StatusCode).ToString(),
                Message = ExtractMessage(responseBody) ?? $"{providerName.ToUpperInvariant()} request failed."
            };
        }

        var code = ExtractFirst(responseBody, "code", "status", "resultCode") ?? "200";
        var message = ExtractMessage(responseBody) ?? "Payment initiated.";
        var externalReference = ExtractFirst(responseBody, "external_reference", "externalReference", "transaction_id", "transactionId", "id", "reference");
        var paymentUrl = ExtractFirst(responseBody, "payment_url", "paymentUrl", "redirect_url", "redirectUrl", "checkout_url", "checkoutUrl");

        var success = IsSuccessCode(code, providerOptions.SuccessCodes);
        return new MobileMoneyInitiationResult
        {
            IsSuccess = success,
            Code = code,
            Message = message,
            ExternalReference = externalReference,
            PaymentUrl = paymentUrl
        };
    }

    private async Task<string?> ResolveBearerTokenAsync(
        string providerName,
        MobileMoneyProviderOptions providerOptions,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(providerOptions.BearerToken))
        {
            return providerOptions.BearerToken;
        }

        if (string.IsNullOrWhiteSpace(providerOptions.TokenUrl) ||
            string.IsNullOrWhiteSpace(providerOptions.TokenClientId) ||
            string.IsNullOrWhiteSpace(providerOptions.TokenClientSecret))
        {
            return null;
        }

        if (_tokenCache.TryGetValue(providerName, out var cached) && cached.ExpiresAtUtc > DateTime.UtcNow.AddSeconds(30))
        {
            return cached.AccessToken;
        }

        var tokenRequest = new HttpRequestMessage(HttpMethod.Post, providerOptions.TokenUrl)
        {
            Content = new FormUrlEncodedContent(BuildTokenForm(providerOptions))
        };

        if (!string.IsNullOrWhiteSpace(providerOptions.ApiKey))
        {
            tokenRequest.Headers.TryAddWithoutValidation(providerOptions.ApiKeyHeaderName, providerOptions.ApiKey);
        }

        using var tokenResponse = await _httpClientFactory.CreateClient("MobileMoney").SendAsync(tokenRequest, cancellationToken);
        var tokenBody = await tokenResponse.Content.ReadAsStringAsync(cancellationToken);

        if (!tokenResponse.IsSuccessStatusCode)
        {
            _logger.LogWarning(
                "Token request failed for {Provider}. Status: {Status}. Body: {Body}",
                providerName,
                (int)tokenResponse.StatusCode,
                tokenBody);
            return null;
        }

        var accessToken = ExtractFirst(tokenBody, providerOptions.TokenResponseProperty, "access_token", "token");
        if (string.IsNullOrWhiteSpace(accessToken))
        {
            _logger.LogWarning("Token response did not include an access token for {Provider}. Body: {Body}", providerName, tokenBody);
            return null;
        }

        var expiresInRaw = ExtractFirst(tokenBody, providerOptions.TokenExpiryProperty, "expires_in");
        var expiresIn = 3600;
        if (int.TryParse(expiresInRaw, out var parsed) && parsed > 0)
        {
            expiresIn = parsed;
        }

        _tokenCache[providerName] = new CachedToken
        {
            AccessToken = accessToken,
            ExpiresAtUtc = DateTime.UtcNow.AddSeconds(expiresIn)
        };

        return accessToken;
    }

    private static IEnumerable<KeyValuePair<string, string>> BuildTokenForm(MobileMoneyProviderOptions providerOptions)
    {
        var form = new List<KeyValuePair<string, string>>
        {
            new("grant_type", providerOptions.TokenGrantType),
            new("client_id", providerOptions.TokenClientId),
            new("client_secret", providerOptions.TokenClientSecret)
        };

        if (!string.IsNullOrWhiteSpace(providerOptions.TokenScope))
        {
            form.Add(new KeyValuePair<string, string>("scope", providerOptions.TokenScope));
        }

        if (!string.IsNullOrWhiteSpace(providerOptions.TokenAudience))
        {
            form.Add(new KeyValuePair<string, string>("audience", providerOptions.TokenAudience));
        }

        return form;
    }

    private static string BuildRequestUri(string baseUrl, string path)
    {
        var normalizedBase = baseUrl.TrimEnd('/');
        var normalizedPath = path.StartsWith('/') ? path : "/" + path;
        return normalizedBase + normalizedPath;
    }

    private static string BuildCallbackUrl(MobileMoneyProviderOptions providerOptions, string providerName)
    {
        if (string.IsNullOrWhiteSpace(providerOptions.CallbackBaseUrl))
        {
            return string.Empty;
        }

        var baseUrl = providerOptions.CallbackBaseUrl.TrimEnd('/');
        return $"{baseUrl}/api/payments/webhook/{providerName}";
    }

    private static bool IsSuccessCode(string code, string[] configuredSuccessCodes)
    {
        if (configuredSuccessCodes is { Length: > 0 })
        {
            return configuredSuccessCodes.Any(c => string.Equals(c, code, StringComparison.OrdinalIgnoreCase));
        }

        return string.Equals(code, "200", StringComparison.OrdinalIgnoreCase) ||
               string.Equals(code, "000", StringComparison.OrdinalIgnoreCase);
    }

    private static string? ExtractMessage(string json)
    {
        return ExtractFirst(json, "message", "description", "status_message", "statusMessage");
    }

    private static string? ExtractFirst(string json, params string[] keys)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            using var doc = JsonDocument.Parse(json);
            return ExtractFromElement(doc.RootElement, keys);
        }
        catch
        {
            return null;
        }
    }

    private static string? ExtractFromElement(JsonElement element, string[] keys)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            foreach (var key in keys)
            {
                if (element.TryGetProperty(key, out var value))
                {
                    var text = value.ToString();
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        return text;
                    }
                }
            }

            foreach (var child in element.EnumerateObject())
            {
                var nested = ExtractFromElement(child.Value, keys);
                if (!string.IsNullOrWhiteSpace(nested))
                {
                    return nested;
                }
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray())
            {
                var nested = ExtractFromElement(item, keys);
                if (!string.IsNullOrWhiteSpace(nested))
                {
                    return nested;
                }
            }
        }

        return null;
    }

    private sealed class CachedToken
    {
        public string AccessToken { get; set; } = string.Empty;
        public DateTime ExpiresAtUtc { get; set; }
    }
}
