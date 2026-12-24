using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSubscriptionPaymentInformation
{
    [JsonProperty("customer")]
    public CreateSubscriptionPaymentInformationCustomer? Customer { get; set; }
}
