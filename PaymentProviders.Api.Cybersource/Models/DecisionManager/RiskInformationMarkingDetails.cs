using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RiskInformationMarkingDetails
{
    [JsonProperty("notes")]
    public string? Notes { get; set; }

    [JsonProperty("reason")]
    public string? Reason { get; set; }

    [JsonProperty("fieldsIncluded")]
    public List<string>? FieldsIncluded { get; set; }

    [JsonProperty("action")]
    public string? Action { get; set; }
}
