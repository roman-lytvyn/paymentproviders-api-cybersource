using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePaymentResultRiskInformation
{
    [JsonProperty("profile")]
    public RiskInformationProfile? Profile { get; set; }

    [JsonProperty("rules")]
    public List<Rules>? Rules { get; set; }

    [JsonProperty("infoCodes")]
    public InfoCodes? InfoCodes { get; set; }

    [JsonProperty("velocity")]
    public Velocity? Velocity { get; set; }

    [JsonProperty("casePriority")]
    public long? CasePriority { get; set; }

    [JsonProperty("localTime")]
    public string? LocalTime { get; set; }

    [JsonProperty("score")]
    public Score? Score { get; set; }

    [JsonProperty("ipAddress")]
    public RiskInformationIpAddress? IpAddress { get; set; }

    [JsonProperty("providers")]
    public Dictionary<string, Dictionary<string, string>>? Providers { get; set; }

    [JsonProperty("travel")]
    public Travel? Travel { get; set; }

    [JsonProperty("processorResults")]
    public ProcessorResults? ProcessorResults { get; set; }
}
