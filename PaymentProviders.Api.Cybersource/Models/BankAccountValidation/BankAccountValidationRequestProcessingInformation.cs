using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BankAccountValidationRequestProcessingInformation
{
    [JsonProperty("validationLevel")]
    public long? ValidationLevel { get; set; }
}
