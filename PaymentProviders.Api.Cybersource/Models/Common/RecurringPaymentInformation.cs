using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RecurringPaymentInformation
{
    [JsonProperty("endDate")]
    public string? EndDate { get; set; }

    [JsonProperty("frequency")]
    public long? Frequency { get; set; }

    [JsonProperty("numberOfPayments")]
    public long? NumberOfPayments { get; set; }

    [JsonProperty("originalPurchaseDate")]
    public string? OriginalPurchaseDate { get; set; }

    [JsonProperty("sequenceNumber")]
    public long? SequenceNumber { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("occurrence")]
    public string? Occurrence { get; set; }

    [JsonProperty("validationIndicator")]
    public string? ValidationIndicator { get; set; }

    [JsonProperty("amountType")]
    public string? AmountType { get; set; }

    [JsonProperty("maximumAmount")]
    public string? MaximumAmount { get; set; }

    [JsonProperty("referenceNumber")]
    public string? ReferenceNumber { get; set; }
}
