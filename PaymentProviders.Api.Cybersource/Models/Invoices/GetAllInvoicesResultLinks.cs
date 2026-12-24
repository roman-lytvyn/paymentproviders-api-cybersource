using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetAllInvoicesResultLinks
{
    [JsonProperty("self")]
    public Self? Self { get; set; }

    [JsonProperty("update")]
    public Self? Update { get; set; }

    [JsonProperty("deliver")]
    public Self? Deliver { get; set; }

    [JsonProperty("cancel")]
    public Self? Cancel { get; set; }
}
