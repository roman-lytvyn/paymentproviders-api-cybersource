using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetFollowOnSubscriptionResultPaymentInstrument
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("bankAccount")]
    public PaymentInstrumentBankAccount? BankAccount { get; set; }

    [JsonProperty("card")]
    public PaymentInstrumentCard? Card { get; set; }

    [JsonProperty("billTo")]
    public DefaultPaymentInstrumentBillTo? BillTo { get; set; }

    [JsonProperty("buyerInformation")]
    public PaymentInstrumentBuyerInformation? BuyerInformation { get; set; }
}
