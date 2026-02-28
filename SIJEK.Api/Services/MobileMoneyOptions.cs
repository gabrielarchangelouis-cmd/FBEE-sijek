using System.Text.Json.Serialization;

public class MobileMoneyOptions
{
    public MobileMoneyProviderOptions Moncash { get; set; } = new();
    public MobileMoneyProviderOptions NatCash { get; set; } = new();

    public MobileMoneyProviderOptions? GetProvider(string provider)
    {
        if (string.Equals(provider, "moncash", StringComparison.OrdinalIgnoreCase)) return Moncash;
        if (string.Equals(provider, "natcash", StringComparison.OrdinalIgnoreCase)) return NatCash;
        return null;
    }
}

public class MobileMoneyProviderOptions
{
    public bool Enabled { get; set; } = false;

    public string BaseUrl { get; set; } = string.Empty;
    public string InitiatePath { get; set; } = string.Empty;

    public string ApiKey { get; set; } = string.Empty;
    public string ApiKeyHeaderName { get; set; } = "X-Api-Key";

    public string ApiSecret { get; set; } = string.Empty;
    public string ApiSecretHeaderName { get; set; } = "X-Api-Secret";

    public string BearerToken { get; set; } = string.Empty;

    public string TokenUrl { get; set; } = string.Empty;
    public string TokenClientId { get; set; } = string.Empty;
    public string TokenClientSecret { get; set; } = string.Empty;
    public string TokenScope { get; set; } = string.Empty;
    public string TokenAudience { get; set; } = string.Empty;
    public string TokenGrantType { get; set; } = "client_credentials";
    public string TokenResponseProperty { get; set; } = "access_token";
    public string TokenType { get; set; } = "Bearer";
    public string TokenExpiryProperty { get; set; } = "expires_in";

    public string MerchantId { get; set; } = string.Empty;
    public string CallbackBaseUrl { get; set; } = string.Empty;

    public MobileMoneyFieldMap FieldMap { get; set; } = new();
    public string[] SuccessCodes { get; set; } = new[] { "200", "000", "SUCCESS", "OK" };
    public MobileMoneyWebhookOptions Webhook { get; set; } = new();
}

public class MobileMoneyFieldMap
{
    public string Reference { get; set; } = "reference";
    public string Amount { get; set; } = "amount";
    public string PhoneNumber { get; set; } = "phoneNumber";
    public string ClientCode { get; set; } = "clientCode";
    public string ClientName { get; set; } = "clientName";
    public string MerchantId { get; set; } = "merchantId";
    public string CallbackUrl { get; set; } = "callbackUrl";
}

public class MobileMoneyWebhookOptions
{
    public bool SignatureVerificationEnabled { get; set; } = false;
    public string SignatureHeaderName { get; set; } = "X-Signature";
    public string Secret { get; set; } = string.Empty;

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public WebhookSignatureAlgorithm Algorithm { get; set; } = WebhookSignatureAlgorithm.HmacSha256;

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public WebhookSignatureEncoding Encoding { get; set; } = WebhookSignatureEncoding.Hex;

    public string TimestampHeaderName { get; set; } = "X-Timestamp";
    public bool UseTimestampInSignaturePayload { get; set; } = false;
    public int MaxTimestampSkewSeconds { get; set; } = 300;
}

public enum WebhookSignatureAlgorithm
{
    HmacSha256 = 1,
    HmacSha512 = 2
}

public enum WebhookSignatureEncoding
{
    Hex = 1,
    Base64 = 2
}
