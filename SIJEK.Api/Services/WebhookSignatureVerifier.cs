using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

public interface IWebhookSignatureVerifier
{
    bool Verify(string provider, string body, IHeaderDictionary headers, out string? error);
}

public class WebhookSignatureVerifier : IWebhookSignatureVerifier
{
    private readonly MobileMoneyOptions _options;

    public WebhookSignatureVerifier(IOptions<MobileMoneyOptions> options)
    {
        _options = options.Value;
    }

    public bool Verify(string provider, string body, IHeaderDictionary headers, out string? error)
    {
        error = null;

        var providerOptions = _options.GetProvider(provider);
        if (providerOptions == null)
        {
            error = "Provider pa rekonet.";
            return false;
        }

        var webhook = providerOptions.Webhook;
        if (!webhook.SignatureVerificationEnabled)
        {
            return true;
        }

        if (string.IsNullOrWhiteSpace(webhook.Secret))
        {
            error = "Webhook secret pa configure.";
            return false;
        }

        if (!headers.TryGetValue(webhook.SignatureHeaderName, out var signatureValues))
        {
            error = $"Header {webhook.SignatureHeaderName} pa jwenn.";
            return false;
        }

        var receivedSignature = NormalizeSignature(signatureValues.ToString());
        if (string.IsNullOrWhiteSpace(receivedSignature))
        {
            error = "Signature vid.";
            return false;
        }

        var payload = body;

        if (webhook.UseTimestampInSignaturePayload)
        {
            if (!headers.TryGetValue(webhook.TimestampHeaderName, out var timestampValues))
            {
                error = $"Header {webhook.TimestampHeaderName} pa jwenn.";
                return false;
            }

            var timestamp = timestampValues.ToString();
            if (!IsTimestampValid(timestamp, webhook.MaxTimestampSkewSeconds))
            {
                error = "Timestamp webhook la pa valid oswa two lwen.";
                return false;
            }

            payload = $"{timestamp}.{body}";
        }

        var computed = ComputeSignature(payload, webhook.Secret, webhook.Algorithm, webhook.Encoding);
        if (!SecureEquals(computed, receivedSignature))
        {
            error = "Signature pa valid.";
            return false;
        }

        return true;
    }

    private static string NormalizeSignature(string signature)
    {
        var trimmed = signature.Trim();
        var idx = trimmed.IndexOf('=');
        if (idx > 0)
        {
            return trimmed[(idx + 1)..].Trim();
        }

        return trimmed;
    }

    private static string ComputeSignature(string payload, string secret, WebhookSignatureAlgorithm algorithm, WebhookSignatureEncoding encoding)
    {
        var payloadBytes = Encoding.UTF8.GetBytes(payload);
        var secretBytes = Encoding.UTF8.GetBytes(secret);

        byte[] hash = algorithm switch
        {
            WebhookSignatureAlgorithm.HmacSha512 => ComputeHmacSha512(payloadBytes, secretBytes),
            _ => ComputeHmacSha256(payloadBytes, secretBytes)
        };

        return encoding switch
        {
            WebhookSignatureEncoding.Base64 => Convert.ToBase64String(hash),
            _ => Convert.ToHexString(hash).ToLowerInvariant()
        };
    }

    private static byte[] ComputeHmacSha256(byte[] payload, byte[] secret)
    {
        using var hmac = new HMACSHA256(secret);
        return hmac.ComputeHash(payload);
    }

    private static byte[] ComputeHmacSha512(byte[] payload, byte[] secret)
    {
        using var hmac = new HMACSHA512(secret);
        return hmac.ComputeHash(payload);
    }

    private static bool SecureEquals(string a, string b)
    {
        var aBytes = Encoding.UTF8.GetBytes(a);
        var bBytes = Encoding.UTF8.GetBytes(b);
        return CryptographicOperations.FixedTimeEquals(aBytes, bBytes);
    }

    private static bool IsTimestampValid(string rawTimestamp, int maxSkewSeconds)
    {
        if (maxSkewSeconds <= 0)
        {
            return true;
        }

        if (long.TryParse(rawTimestamp, out var unixSeconds))
        {
            var ts = DateTimeOffset.FromUnixTimeSeconds(unixSeconds);
            var delta = (DateTimeOffset.UtcNow - ts).Duration();
            return delta.TotalSeconds <= maxSkewSeconds;
        }

        if (DateTimeOffset.TryParse(rawTimestamp, out var parsed))
        {
            var delta = (DateTimeOffset.UtcNow - parsed.ToUniversalTime()).Duration();
            return delta.TotalSeconds <= maxSkewSeconds;
        }

        return false;
    }
}
