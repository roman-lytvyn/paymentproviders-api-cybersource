using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePaymentResultPaymentInformation
{
    [JsonProperty("card")]
    public PaymentAccountInformationCard? Card { get; set; }

    [JsonProperty("tokenizedCard")]
    public PaymentAccountInformationTokenizedCard? TokenizedCard { get; set; }

    [JsonProperty("tokenizedPaymentMethod")]
    public PaymentInformationTokenizedPaymentMethod? TokenizedPaymentMethod { get; set; }

    [JsonProperty("accountFeatures")]
    public AccountFeatures? AccountFeatures { get; set; }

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

    [JsonProperty("scheme")]
    public string? Scheme { get; set; }

    [JsonProperty("bin")]
    public string? Bin { get; set; }

    [JsonProperty("accountType")]
    public string? AccountType { get; set; }

    [JsonProperty("issuer")]
    public string? Issuer { get; set; }

    [JsonProperty("binCountry")]
    public string? BinCountry { get; set; }

    [JsonProperty("eWallet")]
    public PaymentInformationEWallet? EWallet { get; set; }
}
