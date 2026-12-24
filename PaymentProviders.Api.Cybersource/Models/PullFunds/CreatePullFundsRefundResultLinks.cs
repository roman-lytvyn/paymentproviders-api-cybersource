using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePullFundsRefundResultLinks
{
    [JsonProperty("self")]
    public Self? Self { get; set; }
}
