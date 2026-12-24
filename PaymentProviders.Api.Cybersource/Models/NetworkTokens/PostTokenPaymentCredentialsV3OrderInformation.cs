using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PostTokenPaymentCredentialsV3OrderInformation
{
    [JsonProperty("amountDetails")]
    public PostTokenPaymentCredentialsV3OrderInformationAmountDetails? AmountDetails { get; set; }

    [JsonProperty("billTo")]
    public PostTokenizedCardBillTo? BillTo { get; set; }
}
