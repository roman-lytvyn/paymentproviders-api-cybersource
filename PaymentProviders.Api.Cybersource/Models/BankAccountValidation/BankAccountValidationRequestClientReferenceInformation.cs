using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BankAccountValidationRequestClientReferenceInformation
{
    [JsonProperty("code")]
    public string? Code { get; set; }
}
