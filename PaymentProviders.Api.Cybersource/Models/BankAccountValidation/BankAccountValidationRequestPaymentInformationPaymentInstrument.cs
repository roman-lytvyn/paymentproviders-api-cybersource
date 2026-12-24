using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BankAccountValidationRequestPaymentInformationPaymentInstrument
{
    [JsonProperty("id")]
    public string? Id { get; set; }
}
