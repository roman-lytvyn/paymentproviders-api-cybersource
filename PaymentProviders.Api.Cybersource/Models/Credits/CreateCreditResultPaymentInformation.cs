using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateCreditResultPaymentInformation
{
    [JsonProperty("bank")]
    public PaymentInformationBank? Bank { get; set; }

    [JsonProperty("customer")]
    public Customer? Customer { get; set; }

    [JsonProperty("paymentInstrument")]
    public PaymentInstrument? PaymentInstrument { get; set; }

    [JsonProperty("instrumentIdentifier")]
    public PaymentInformationInstrumentIdentifier? InstrumentIdentifier { get; set; }

    [JsonProperty("shippingAddress")]
    public ShippingAddress? ShippingAddress { get; set; }

    [JsonProperty("accountFeatures")]
    public CreateCreditResultPaymentInformationAccountFeatures? AccountFeatures { get; set; }
}
