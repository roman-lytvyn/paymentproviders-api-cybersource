using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOrderClientReferenceInformation
{
    [JsonProperty("reconciliationId")]
    public string? ReconciliationId { get; set; }
}
