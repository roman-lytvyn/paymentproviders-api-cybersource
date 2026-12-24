using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultTokenInformation
{
    [JsonProperty("customer")]
    public TokenInformationCustomer? Customer { get; set; }

    [JsonProperty("paymentInstrument")]
    public CreatePaymentResultTokenInformationPaymentInstrument? PaymentInstrument { get; set; }

    [JsonProperty("shippingAddress")]
    public CreatePaymentResultTokenInformationShippingAddress? ShippingAddress { get; set; }

    [JsonProperty("instrumentIdentifier")]
    public GetTransactionResultPaymentInformationInstrumentIdentifier? InstrumentIdentifier { get; set; }

    [JsonProperty("jti")]
    public string? Jti { get; set; }

    [JsonProperty("transientTokenJwt")]
    public string? TransientTokenJwt { get; set; }
}
