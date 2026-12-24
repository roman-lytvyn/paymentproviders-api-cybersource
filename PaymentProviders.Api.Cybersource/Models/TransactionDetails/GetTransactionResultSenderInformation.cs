using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultSenderInformation
{
    [JsonProperty("referenceNumber")]
    public string? ReferenceNumber { get; set; }
}
