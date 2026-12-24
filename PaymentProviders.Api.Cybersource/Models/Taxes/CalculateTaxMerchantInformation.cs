using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CalculateTaxMerchantInformation
{
    [JsonProperty("vatRegistrationNumber")]
    public string? VatRegistrationNumber { get; set; }
}
