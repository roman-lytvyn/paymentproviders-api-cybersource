using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCasePaymentInformation
{
    [JsonProperty("card")]
    public CreateBundledDecisionManagerCasePaymentInformationCard? Card { get; set; }

    [JsonProperty("tokenizedCard")]
    public CreateBundledDecisionManagerCasePaymentInformationTokenizedCard? TokenizedCard { get; set; }

    [JsonProperty("customer")]
    public Customer? Customer { get; set; }

    [JsonProperty("bank")]
    public Bank? Bank { get; set; }

    [JsonProperty("method")]
    public string? Method { get; set; }

    [JsonProperty("paymentType")]
    public CreateBundledDecisionManagerCasePaymentInformationPaymentType? PaymentType { get; set; }

    [JsonProperty("paymentAccountReference")]
    public PaymentInformationPaymentAccountReference? PaymentAccountReference { get; set; }
}
