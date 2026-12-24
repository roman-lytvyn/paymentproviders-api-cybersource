using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePullFundsRefundRequest
{
    [JsonProperty("clientReferenceInformation")]
    public CreatePullFundsTransferClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("orderInformation")]
    public CreatePullFundsRefundOrderInformation? OrderInformation { get; set; }
}
