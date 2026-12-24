using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsDeRegistrationResultAgreementInformation
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("dateSigned")]
    public string? DateSigned { get; set; }

    [JsonProperty("dateCreated")]
    public string? DateCreated { get; set; }

    [JsonProperty("dateRevoked")]
    public string? DateRevoked { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("frequency")]
    public string? Frequency { get; set; }

    [JsonProperty("encodedHtml")]
    public string? EncodedHtml { get; set; }

    [JsonProperty("encodedHtmlPopup")]
    public string? EncodedHtmlPopup { get; set; }

    [JsonProperty("url")]
    public string? Url { get; set; }

    [JsonProperty("transactionId")]
    public string? TransactionId { get; set; }
}
