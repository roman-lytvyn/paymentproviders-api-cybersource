using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CheckPayerAuthEnrollmentRiskInformation
{
    [JsonProperty("buyerHistory")]
    public CheckPayerAuthEnrollmentRiskInformationBuyerHistory? BuyerHistory { get; set; }
}
