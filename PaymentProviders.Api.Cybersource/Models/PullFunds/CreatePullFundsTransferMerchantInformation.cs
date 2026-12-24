using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePullFundsTransferMerchantInformation
{
    [JsonProperty("merchantDescriptor")]
    public CreatePullFundsTransferMerchantInformationMerchantDescriptor? MerchantDescriptor { get; set; }
}
