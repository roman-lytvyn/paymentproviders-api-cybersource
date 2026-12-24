using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultPaymentInformationInstrumentIdentifier
{
    [JsonProperty("id")]
    public string? Id { get; set; }
}
