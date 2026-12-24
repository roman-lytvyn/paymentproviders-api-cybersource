using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePushFundsTransferResultProcessingInformation
{
    [JsonProperty("domesticNationalNet")]
    public DomesticNationalNet? DomesticNationalNet { get; set; }
}
