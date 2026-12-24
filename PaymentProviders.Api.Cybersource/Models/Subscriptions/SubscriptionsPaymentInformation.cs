using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class SubscriptionsPaymentInformation
{
    [JsonProperty("customer")]
    public SubscriptionsPaymentInformationCustomer? Customer { get; set; }
}
