using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BankAccountValidation
{
    [JsonProperty("rawValidationCode")]
    public long? RawValidationCode { get; set; }

    [JsonProperty("resultCode")]
    public long? ResultCode { get; set; }

    [JsonProperty("resultMessage")]
    public string? ResultMessage { get; set; }
}
