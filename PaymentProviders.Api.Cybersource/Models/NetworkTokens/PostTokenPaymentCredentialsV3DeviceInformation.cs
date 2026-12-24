using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PostTokenPaymentCredentialsV3DeviceInformation
{
    [JsonProperty("platformType")]
    public string? PlatformType { get; set; }

    [JsonProperty("ipAddress")]
    public string? IpAddress { get; set; }

    [JsonProperty("httpAcceptContent")]
    public string? HttpAcceptContent { get; set; }

    [JsonProperty("httpBrowserLanguage")]
    public string? HttpBrowserLanguage { get; set; }

    [JsonProperty("httpBrowserJavaEnabled")]
    public bool? HttpBrowserJavaEnabled { get; set; }

    [JsonProperty("httpBrowserJavaScriptEnabled")]
    public bool? HttpBrowserJavaScriptEnabled { get; set; }

    [JsonProperty("httpBrowserColorDepth")]
    public string? HttpBrowserColorDepth { get; set; }

    [JsonProperty("httpBrowserScreenHeight")]
    public string? HttpBrowserScreenHeight { get; set; }

    [JsonProperty("httpBrowserScreenWidth")]
    public string? HttpBrowserScreenWidth { get; set; }

    [JsonProperty("httpBrowserTimeDifference")]
    public string? HttpBrowserTimeDifference { get; set; }

    [JsonProperty("userAgentBrowserValue")]
    public string? UserAgentBrowserValue { get; set; }
}
