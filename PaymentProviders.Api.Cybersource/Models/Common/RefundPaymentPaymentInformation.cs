using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefundPaymentPaymentInformation
{
    [JsonProperty("card")]
    public RefundPaymentPaymentInformationCard? Card { get; set; }

    [JsonProperty("bank")]
    public RefundPaymentPaymentInformationBank? Bank { get; set; }

    [JsonProperty("tokenizedCard")]
    public TokenizedCard? TokenizedCard { get; set; }

    [JsonProperty("fluidData")]
    public FluidData? FluidData { get; set; }

    [JsonProperty("customer")]
    public Customer? Customer { get; set; }

    [JsonProperty("paymentInstrument")]
    public PaymentInstrument? PaymentInstrument { get; set; }

    [JsonProperty("instrumentIdentifier")]
    public InstrumentIdentifier? InstrumentIdentifier { get; set; }

    [JsonProperty("shippingAddress")]
    public ShippingAddress? ShippingAddress { get; set; }

    [JsonProperty("legacyToken")]
    public LegacyToken? LegacyToken { get; set; }

    [JsonProperty("paymentType")]
    public RefundPaymentPaymentInformationPaymentType? PaymentType { get; set; }

    [JsonProperty("eWallet")]
    public RefundPaymentPaymentInformationEWallet? EWallet { get; set; }

    [JsonProperty("paymentAccountReference")]
    public PaymentAccountReference? PaymentAccountReference { get; set; }

    [JsonProperty("thirdPartyToken")]
    public ThirdPartyToken? ThirdPartyToken { get; set; }

    [JsonProperty("initiationChannel")]
    public string? InitiationChannel { get; set; }
}
