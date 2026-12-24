using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TokenInformation
{
    [JsonProperty("jti")]
    public string? Jti { get; set; }

    [JsonProperty("transientTokenJwt")]
    public string? TransientTokenJwt { get; set; }

    [JsonProperty("paymentInstrument")]
    public TokenInformationPaymentInstrument? PaymentInstrument { get; set; }

    [JsonProperty("shippingAddress")]
    public TokenInformationShippingAddress? ShippingAddress { get; set; }

    [JsonProperty("networkTokenOption")]
    public string? NetworkTokenOption { get; set; }

    [JsonProperty("tokenProvisioningInformation")]
    public TokenProvisioningInformation? TokenProvisioningInformation { get; set; }

    [JsonProperty("clientCorrelationId")]
    public string? ClientCorrelationId { get; set; }

    [JsonProperty("tokenAuthenticationInformation")]
    public TokenAuthenticationInformation? TokenAuthenticationInformation { get; set; }
}
