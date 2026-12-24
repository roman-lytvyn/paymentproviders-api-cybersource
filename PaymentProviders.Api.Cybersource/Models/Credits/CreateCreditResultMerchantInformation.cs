using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateCreditResultMerchantInformation
{
    [JsonProperty("categoryCode")]
    public string? CategoryCode { get; set; }
}
