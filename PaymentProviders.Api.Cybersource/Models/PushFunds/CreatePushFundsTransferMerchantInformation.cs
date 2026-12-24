using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePushFundsTransferMerchantInformation
{
    [JsonProperty("categoryCode")]
    public long? CategoryCode { get; set; }

    [JsonProperty("merchantDescriptor")]
    public CreatePushFundsTransferMerchantInformationMerchantDescriptor? MerchantDescriptor { get; set; }
}
