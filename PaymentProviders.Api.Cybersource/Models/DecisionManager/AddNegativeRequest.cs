using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AddNegativeRequest
{
    [JsonProperty("orderInformation")]
    public AddNegativeOrderInformation? OrderInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public AddNegativePaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public CreateBundledDecisionManagerCaseResultClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("deviceInformation")]
    public AddNegativeDeviceInformation? DeviceInformation { get; set; }

    [JsonProperty("riskInformation")]
    public AddNegativeRiskInformation? RiskInformation { get; set; }

    [JsonProperty("buyerInformation")]
    public AddNegativeBuyerInformation? BuyerInformation { get; set; }
}
