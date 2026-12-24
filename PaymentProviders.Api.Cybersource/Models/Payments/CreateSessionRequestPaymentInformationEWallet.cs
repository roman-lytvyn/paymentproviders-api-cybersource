using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSessionRequestPaymentInformationEWallet
{
    [JsonProperty("fundingSource")]
    public string? FundingSource { get; set; }
}
