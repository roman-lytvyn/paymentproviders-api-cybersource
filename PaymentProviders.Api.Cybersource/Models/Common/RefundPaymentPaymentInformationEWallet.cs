using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefundPaymentPaymentInformationEWallet
{
    [JsonProperty("fundingSource")]
    public string? FundingSource { get; set; }
}
