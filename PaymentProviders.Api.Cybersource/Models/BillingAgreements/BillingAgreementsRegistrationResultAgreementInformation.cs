using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsRegistrationResultAgreementInformation
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("dateSigned")]
    public string? DateSigned { get; set; }

    [JsonProperty("dateCreated")]
    public string? DateCreated { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("frequency")]
    public string? Frequency { get; set; }

    [JsonProperty("occurrencesPerPeriod")]
    public long? OccurrencesPerPeriod { get; set; }

    [JsonProperty("startDate")]
    public string? StartDate { get; set; }

    [JsonProperty("endDate")]
    public string? EndDate { get; set; }

    [JsonProperty("encodedHtml")]
    public string? EncodedHtml { get; set; }

    [JsonProperty("encodedHtmlPopup")]
    public string? EncodedHtmlPopup { get; set; }

    [JsonProperty("url")]
    public string? Url { get; set; }
}
