using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CheckPayerAuthEnrollmentDeviceInformation
{
    [JsonProperty("ipAddress")]
    public string? IpAddress { get; set; }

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
