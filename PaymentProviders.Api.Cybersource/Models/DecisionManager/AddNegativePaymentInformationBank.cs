using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AddNegativePaymentInformationBank
{
    [JsonProperty("accountNumber")]
    public string? AccountNumber { get; set; }

    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("iban")]
    public string? Iban { get; set; }
}
