using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionSummariesOrderInformation
{
    [JsonProperty("billTo")]
    public TransactionSummariesOrderInformationBillTo? BillTo { get; set; }

    [JsonProperty("shipTo")]
    public TransactionSummariesOrderInformationShipTo? ShipTo { get; set; }

    [JsonProperty("amountDetails")]
    public ReversalInformationAmountDetails? AmountDetails { get; set; }
}
