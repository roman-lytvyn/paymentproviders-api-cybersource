using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionSummariesPaymentInformation
{
    [JsonProperty("paymentType")]
    public TransactionSummariesPaymentInformationPaymentType? PaymentType { get; set; }

    [JsonProperty("customer")]
    public PaymentInformationCustomer? Customer { get; set; }

    [JsonProperty("card")]
    public TransactionSummariesPaymentInformationCard? Card { get; set; }

    [JsonProperty("bank")]
    public TransactionSummariesPaymentInformationBank? Bank { get; set; }
}
