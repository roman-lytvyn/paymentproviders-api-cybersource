using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePushFundsTransferResultPaymentInformation
{
    [JsonProperty("tokenizedCard")]
    public CreatePushFundsTransferResultPaymentInformationTokenizedCard? TokenizedCard { get; set; }
}
