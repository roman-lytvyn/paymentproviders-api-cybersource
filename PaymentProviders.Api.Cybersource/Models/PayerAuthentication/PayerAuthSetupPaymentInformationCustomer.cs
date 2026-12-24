using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PayerAuthSetupPaymentInformationCustomer
{
    [JsonProperty("customerId")]
    public string? CustomerId { get; set; }
}
