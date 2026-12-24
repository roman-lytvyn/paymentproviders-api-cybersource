using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsRegistrationAgreementInformation
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("dateSigned")]
    public string? DateSigned { get; set; }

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
}
