using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePushFundsTransferResultPaymentInformationTokenizedCard
{
    [JsonProperty("assuranceMethod")]
    public string? AssuranceMethod { get; set; }
}
