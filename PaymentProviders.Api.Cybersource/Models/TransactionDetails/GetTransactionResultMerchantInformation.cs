using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultMerchantInformation
{
    [JsonProperty("merchantDescriptor")]
    public GetTransactionResultMerchantInformationMerchantDescriptor? MerchantDescriptor { get; set; }

    [JsonProperty("acquirerId")]
    public string? AcquirerId { get; set; }
}
