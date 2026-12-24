using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultPaymentInformationFluidData
{
    [JsonProperty("descriptor")]
    public string? Descriptor { get; set; }
}
