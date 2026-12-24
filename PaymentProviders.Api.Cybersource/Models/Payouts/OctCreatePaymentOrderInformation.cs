using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class OctCreatePaymentOrderInformation
{
    [JsonProperty("amountDetails")]
    public OctCreatePaymentOrderInformationAmountDetails? AmountDetails { get; set; }

    [JsonProperty("billTo")]
    public OctCreatePaymentOrderInformationBillTo? BillTo { get; set; }

    [JsonProperty("isCryptocurrencyPurchase")]
    public string? IsCryptocurrencyPurchase { get; set; }
}
