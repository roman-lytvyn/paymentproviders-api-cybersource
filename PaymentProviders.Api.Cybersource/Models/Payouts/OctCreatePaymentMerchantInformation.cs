using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class OctCreatePaymentMerchantInformation
{
    [JsonProperty("categoryCode")]
    public long? CategoryCode { get; set; }

    [JsonProperty("submitLocalDateTime")]
    public string? SubmitLocalDateTime { get; set; }

    [JsonProperty("vatRegistrationNumber")]
    public string? VatRegistrationNumber { get; set; }

    [JsonProperty("merchantDescriptor")]
    public OctCreatePaymentMerchantInformationMerchantDescriptor? MerchantDescriptor { get; set; }
}
