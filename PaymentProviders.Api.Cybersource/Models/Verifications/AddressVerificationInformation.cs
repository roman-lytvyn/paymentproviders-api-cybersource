using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AddressVerificationInformation
{
    [JsonProperty("addressType")]
    public string? AddressType { get; set; }

    [JsonProperty("barCode")]
    public BarCode? BarCode { get; set; }

    [JsonProperty("applicableRegion")]
    public string? ApplicableRegion { get; set; }

    [JsonProperty("errorCode")]
    public string? ErrorCode { get; set; }

    [JsonProperty("statusCode")]
    public string? StatusCode { get; set; }

    [JsonProperty("careOf")]
    public string? CareOf { get; set; }

    [JsonProperty("matchScore")]
    public long? MatchScore { get; set; }

    [JsonProperty("standardAddress")]
    public StandardAddress? StandardAddress { get; set; }
}
