using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetMerchantDefinedFieldsDefinitionsResult
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("fieldType")]
    public string? FieldType { get; set; }

    [JsonProperty("label")]
    public string? Label { get; set; }

    [JsonProperty("customerVisible")]
    public bool? CustomerVisible { get; set; }

    [JsonProperty("textMinLength")]
    public long? TextMinLength { get; set; }

    [JsonProperty("textMaxLength")]
    public long? TextMaxLength { get; set; }

    [JsonProperty("possibleValues")]
    public string? PossibleValues { get; set; }

    [JsonProperty("textDefaultValue")]
    public string? TextDefaultValue { get; set; }

    [JsonProperty("merchantId")]
    public string? MerchantId { get; set; }

    [JsonProperty("referenceType")]
    public string? ReferenceType { get; set; }

    [JsonProperty("readOnly")]
    public bool? ReadOnly { get; set; }

    [JsonProperty("merchantDefinedDataIndex")]
    public long? MerchantDefinedDataIndex { get; set; }
}
