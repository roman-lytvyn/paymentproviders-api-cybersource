using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefreshPaymentStatusResultOrderInformationAmountDetails
{
    [JsonProperty("refundBalance")]
    public string? RefundBalance { get; set; }
}
