using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CustomLabels
{
    [JsonProperty("key")]
    public string? Key { get; set; }

    [JsonProperty("value")]
    public string? Value { get; set; }

    [JsonProperty("hidden")]
    public bool? Hidden { get; set; }

    [JsonProperty("hiddenForInvoice")]
    public bool? HiddenForInvoice { get; set; }

    [JsonProperty("hiddenForItem")]
    public bool? HiddenForItem { get; set; }
}
