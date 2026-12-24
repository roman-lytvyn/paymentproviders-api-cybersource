using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultAcquirerInformation
{
    [JsonProperty("acquirerMerchantId")]
    public string? AcquirerMerchantId { get; set; }
}
