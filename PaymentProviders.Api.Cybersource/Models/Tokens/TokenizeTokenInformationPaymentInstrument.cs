using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TokenizeTokenInformationPaymentInstrument
{
    [JsonProperty("_links")]
    public DefaultPaymentInstrumentLinks? Links { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("object")]
    public string? Object { get; set; }

    [JsonProperty("default")]
    public bool? Default { get; set; }

    [JsonProperty("state")]
    public string? State { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("bankAccount")]
    public DefaultPaymentInstrumentBankAccount? BankAccount { get; set; }

    [JsonProperty("card")]
    public DefaultPaymentInstrumentCard? Card { get; set; }

    [JsonProperty("buyerInformation")]
    public DefaultPaymentInstrumentBuyerInformation? BuyerInformation { get; set; }

    [JsonProperty("billTo")]
    public DefaultPaymentInstrumentBillTo? BillTo { get; set; }

    [JsonProperty("processingInformation")]
    public DefaultPaymentInstrumentProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("merchantInformation")]
    public DefaultPaymentInstrumentMerchantInformation? MerchantInformation { get; set; }

    [JsonProperty("instrumentIdentifier")]
    public DefaultPaymentInstrumentInstrumentIdentifier? InstrumentIdentifier { get; set; }

    [JsonProperty("metadata")]
    public DefaultPaymentInstrumentMetadata? Metadata { get; set; }

    [JsonProperty("_embedded")]
    public DefaultPaymentInstrumentEmbedded? Embedded { get; set; }
}
