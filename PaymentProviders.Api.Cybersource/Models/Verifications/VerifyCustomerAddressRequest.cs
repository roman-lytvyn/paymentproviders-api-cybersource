using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class VerifyCustomerAddressRequest
{
    [JsonProperty("clientReferenceInformation")]
    public CreateBundledDecisionManagerCaseResultClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("orderInformation")]
    public VerifyCustomerAddressOrderInformation? OrderInformation { get; set; }

    [JsonProperty("buyerInformation")]
    public VerifyCustomerAddressBuyerInformation? BuyerInformation { get; set; }
}
