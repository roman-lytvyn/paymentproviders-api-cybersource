using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefundPaymentMerchantInformation
{
    [JsonProperty("merchantDescriptor")]
    public MerchantDescriptor? MerchantDescriptor { get; set; }

    [JsonProperty("categoryCode")]
    public long? CategoryCode { get; set; }

    [JsonProperty("vatRegistrationNumber")]
    public string? VatRegistrationNumber { get; set; }

    [JsonProperty("cardAcceptorReferenceNumber")]
    public string? CardAcceptorReferenceNumber { get; set; }

    [JsonProperty("taxId")]
    public string? TaxId { get; set; }
}
