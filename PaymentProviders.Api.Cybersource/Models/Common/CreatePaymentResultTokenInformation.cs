using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePaymentResultTokenInformation
{
    [JsonProperty("instrumentidentifierNew")]
    public bool? InstrumentidentifierNew { get; set; }

    [JsonProperty("customer")]
    public TokenInformationCustomer? Customer { get; set; }

    [JsonProperty("paymentInstrument")]
    public CreatePaymentResultTokenInformationPaymentInstrument? PaymentInstrument { get; set; }

    [JsonProperty("shippingAddress")]
    public CreatePaymentResultTokenInformationShippingAddress? ShippingAddress { get; set; }

    [JsonProperty("instrumentIdentifier")]
    public TokenInformationInstrumentIdentifier? InstrumentIdentifier { get; set; }

    [JsonProperty("thirdPartyToken")]
    public TokenInformationThirdPartyToken? ThirdPartyToken { get; set; }
}
