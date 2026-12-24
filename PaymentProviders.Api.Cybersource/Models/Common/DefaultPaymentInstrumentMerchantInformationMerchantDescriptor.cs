using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class DefaultPaymentInstrumentMerchantInformationMerchantDescriptor
{
    [JsonProperty("alternateName")]
    public string? AlternateName { get; set; }
}
