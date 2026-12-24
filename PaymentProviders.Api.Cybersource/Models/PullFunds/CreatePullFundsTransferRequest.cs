using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePullFundsTransferRequest
{
    [JsonProperty("clientReferenceInformation")]
    public CreatePullFundsTransferClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("orderInformation")]
    public CreatePullFundsTransferOrderInformation? OrderInformation { get; set; }

    [JsonProperty("processingInformation")]
    public CreatePullFundsTransferProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("recipientInformation")]
    public CreatePullFundsTransferRecipientInformation? RecipientInformation { get; set; }

    [JsonProperty("senderInformation")]
    public CreatePullFundsTransferSenderInformation? SenderInformation { get; set; }

    [JsonProperty("buyerInformation")]
    public CreatePullFundsTransferBuyerInformation? BuyerInformation { get; set; }

    [JsonProperty("aggregatorInformation")]
    public CreatePullFundsTransferAggregatorInformation? AggregatorInformation { get; set; }

    [JsonProperty("merchantInformation")]
    public CreatePullFundsTransferMerchantInformation? MerchantInformation { get; set; }
}
