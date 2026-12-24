using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class DefaultPaymentInstrumentMerchantInformation
{
    [JsonProperty("merchantDescriptor")]
    public DefaultPaymentInstrumentMerchantInformationMerchantDescriptor? MerchantDescriptor { get; set; }
}
