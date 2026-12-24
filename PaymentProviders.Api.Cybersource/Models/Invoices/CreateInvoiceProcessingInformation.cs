using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateInvoiceProcessingInformation
{
    [JsonProperty("requestPhone")]
    public bool? RequestPhone { get; set; }

    [JsonProperty("requestShipping")]
    public bool? RequestShipping { get; set; }
}
