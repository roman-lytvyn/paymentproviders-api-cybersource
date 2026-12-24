using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class MerchantDefinedFieldValues
{
    [JsonProperty("definitionId")]
    public long? DefinitionId { get; set; }

    [JsonProperty("value")]
    public string? Value { get; set; }
}
