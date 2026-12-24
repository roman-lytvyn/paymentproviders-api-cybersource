using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentInformationCustomer
{
    [JsonProperty("customerId")]
    public string? CustomerId { get; set; }
}
