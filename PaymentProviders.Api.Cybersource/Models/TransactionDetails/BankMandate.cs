using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BankMandate
{
    [JsonProperty("referenceNumber")]
    public string? ReferenceNumber { get; set; }

    [JsonProperty("recurringType")]
    public string? RecurringType { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }
}
