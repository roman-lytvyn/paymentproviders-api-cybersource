using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSessionRequestResultPaymentInformationEWallet
{
    [JsonProperty("fundingSource")]
    public string? FundingSource { get; set; }
}
