using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCaseDeviceInformation
{
    [JsonProperty("cookiesAccepted")]
    public string? CookiesAccepted { get; set; }

    [JsonProperty("ipAddress")]
    public string? IpAddress { get; set; }

    [JsonProperty("hostName")]
    public string? HostName { get; set; }

    [JsonProperty("fingerprintSessionId")]
    public string? FingerprintSessionId { get; set; }

    [JsonProperty("useRawFingerprintSessionId")]
    public bool? UseRawFingerprintSessionId { get; set; }

    [JsonProperty("httpBrowserEmail")]
    public string? HttpBrowserEmail { get; set; }

    [JsonProperty("userAgent")]
    public string? UserAgent { get; set; }

    [JsonProperty("rawData")]
    public List<RawData>? RawData { get; set; }

    [JsonProperty("httpAcceptBrowserValue")]
    public string? HttpAcceptBrowserValue { get; set; }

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
