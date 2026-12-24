using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BankAccountValidationRequestPaymentInformationInstrumentIdentifier
{
    [JsonProperty("id")]
    public string? Id { get; set; }
}
