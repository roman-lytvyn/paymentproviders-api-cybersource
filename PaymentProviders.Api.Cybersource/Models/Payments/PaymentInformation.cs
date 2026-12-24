using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentInformation
{
    [JsonProperty("card")]
    public Card? Card { get; set; }

    [JsonProperty("tokenizedCard")]
    public TokenizedCard? TokenizedCard { get; set; }

    [JsonProperty("tokenizedPaymentMethod")]
    public TokenizedPaymentMethod? TokenizedPaymentMethod { get; set; }

    [JsonProperty("directDebit")]
    public DirectDebit? DirectDebit { get; set; }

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

    [JsonProperty("bank")]
    public Bank? Bank { get; set; }

    [JsonProperty("options")]
    public Options? Options { get; set; }

    [JsonProperty("paymentType")]
    public PaymentType? PaymentType { get; set; }

    [JsonProperty("initiationChannel")]
    public string? InitiationChannel { get; set; }

    [JsonProperty("sepa")]
    public Sepa? Sepa { get; set; }

    [JsonProperty("eWallet")]
    public EWallet? EWallet { get; set; }

    [JsonProperty("paymentAccountReference")]
    public PaymentAccountReference? PaymentAccountReference { get; set; }

    [JsonProperty("thirdPartyToken")]
    public ThirdPartyToken? ThirdPartyToken { get; set; }

    [JsonProperty("merchantLimitedAcceptanceIndicator")]
    public string? MerchantLimitedAcceptanceIndicator { get; set; }
}
