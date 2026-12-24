using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class UpdateOrderPaymentInformation
{
    [JsonProperty("paymentType")]
    public CreateOrderPaymentInformationPaymentType? PaymentType { get; set; }
}
