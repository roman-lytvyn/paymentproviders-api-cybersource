using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CalculateTaxBuyerInformation
{
    [JsonProperty("vatRegistrationNumber")]
    public string? VatRegistrationNumber { get; set; }
}
