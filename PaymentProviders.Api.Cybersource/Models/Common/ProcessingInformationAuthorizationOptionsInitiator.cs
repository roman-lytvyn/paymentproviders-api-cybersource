using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ProcessingInformationAuthorizationOptionsInitiator
{
    [JsonProperty("merchantInitiatedTransaction")]
    public InitiatorMerchantInitiatedTransaction? MerchantInitiatedTransaction { get; set; }
}
