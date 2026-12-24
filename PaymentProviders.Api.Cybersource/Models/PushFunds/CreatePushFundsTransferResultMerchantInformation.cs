using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePushFundsTransferResultMerchantInformation
{
    [JsonProperty("merchantDescriptor")]
    public CreatePushFundsTransferResultMerchantInformationMerchantDescriptor? MerchantDescriptor { get; set; }
}
