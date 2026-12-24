using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetAccountInfoPaymentInformationCard
{
    [JsonProperty("number")]
    public string? Number { get; set; }
}
