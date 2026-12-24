using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateCreditResultPaymentInformationAccountFeatures
{
    [JsonProperty("category")]
    public string? Category { get; set; }
}
