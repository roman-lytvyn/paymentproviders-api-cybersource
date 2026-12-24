using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TokenizeTokenInformation
{
    [JsonProperty("jti")]
    public string? Jti { get; set; }

    [JsonProperty("transientTokenJwt")]
    public string? TransientTokenJwt { get; set; }

    [JsonProperty("customer")]
    public TokenizeTokenInformationCustomer? Customer { get; set; }

    [JsonProperty("shippingAddress")]
    public TokenizeTokenInformationShippingAddress? ShippingAddress { get; set; }

    [JsonProperty("paymentInstrument")]
    public TokenizeTokenInformationPaymentInstrument? PaymentInstrument { get; set; }

    [JsonProperty("instrumentIdentifier")]
    public TokenizeTokenInformationInstrumentIdentifier? InstrumentIdentifier { get; set; }
}
