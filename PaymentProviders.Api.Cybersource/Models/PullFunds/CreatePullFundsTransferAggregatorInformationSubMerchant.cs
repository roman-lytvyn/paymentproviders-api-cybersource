using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePullFundsTransferAggregatorInformationSubMerchant
{
    [JsonProperty("id")]
    public string? Id { get; set; }
}
