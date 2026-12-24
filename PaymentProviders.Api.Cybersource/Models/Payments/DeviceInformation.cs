using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class DeviceInformation
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("hostName")]
    public string? HostName { get; set; }

    [JsonProperty("ipAddress")]
    public string? IpAddress { get; set; }

    [JsonProperty("userAgent")]
    public string? UserAgent { get; set; }

    [JsonProperty("fingerprintSessionId")]
    public string? FingerprintSessionId { get; set; }

    [JsonProperty("useRawFingerprintSessionId")]
    public bool? UseRawFingerprintSessionId { get; set; }

    [JsonProperty("deviceType")]
    public string? DeviceType { get; set; }

    [JsonProperty("appUrl")]
    public string? AppUrl { get; set; }

    [JsonProperty("metadata")]
    public string? Metadata { get; set; }

    [JsonProperty("rawData")]
    public List<RawData>? RawData { get; set; }

    [JsonProperty("httpAcceptBrowserValue")]
    public string? HttpAcceptBrowserValue { get; set; }

    [JsonProperty("httpAcceptContent")]
    public string? HttpAcceptContent { get; set; }

    [JsonProperty("httpBrowserEmail")]
    public string? HttpBrowserEmail { get; set; }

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
