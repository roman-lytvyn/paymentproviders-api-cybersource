using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateCreditProcessingInformationPurchaseOptions
{
    [JsonProperty("isElectronicBenefitsTransfer")]
    public bool? IsElectronicBenefitsTransfer { get; set; }
}
