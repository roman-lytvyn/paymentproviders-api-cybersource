using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TokenizeTokenInformationInstrumentIdentifier
{
    [JsonProperty("_links")]
    public InstrumentIdentifierLinks? Links { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("object")]
    public string? Object { get; set; }

    [JsonProperty("state")]
    public string? State { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("source")]
    public string? Source { get; set; }

    [JsonProperty("tokenProvisioningInformation")]
    public TokenProvisioningInformation? TokenProvisioningInformation { get; set; }

    [JsonProperty("card")]
    public InstrumentIdentifierCard? Card { get; set; }

    [JsonProperty("pointOfSaleInformation")]
    public InstrumentIdentifierPointOfSaleInformation? PointOfSaleInformation { get; set; }

    [JsonProperty("bankAccount")]
    public InstrumentIdentifierBankAccount? BankAccount { get; set; }

    [JsonProperty("tokenizedCard")]
    public InstrumentIdentifierTokenizedCard? TokenizedCard { get; set; }

    [JsonProperty("issuer")]
    public InstrumentIdentifierIssuer? Issuer { get; set; }

    [JsonProperty("processingInformation")]
    public InstrumentIdentifierProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("billTo")]
    public InstrumentIdentifierBillTo? BillTo { get; set; }

    [JsonProperty("metadata")]
    public InstrumentIdentifierMetadata? Metadata { get; set; }

    [JsonProperty("_embedded")]
    public Embedded? Embedded { get; set; }
}
