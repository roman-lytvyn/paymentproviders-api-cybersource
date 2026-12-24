using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSessionRequestRequest
{
    [JsonProperty("clientReferenceInformation")]
    public RefreshPaymentStatusClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("processingInformation")]
    public CreateSessionRequestProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public CreateSessionRequestPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("orderInformation")]
    public CreateSessionRequestOrderInformation? OrderInformation { get; set; }

    [JsonProperty("orderHistory")]
    public List<OrderHistory>? OrderHistory { get; set; }

    [JsonProperty("buyerInformation")]
    public CreateSessionRequestBuyerInformation? BuyerInformation { get; set; }

    [JsonProperty("deviceInformation")]
    public CreateSessionRequestDeviceInformation? DeviceInformation { get; set; }

    [JsonProperty("merchantInformation")]
    public CreateSessionRequestMerchantInformation? MerchantInformation { get; set; }

    [JsonProperty("userInterface")]
    public UserInterface? UserInterface { get; set; }

    [JsonProperty("merchantDefinedInformation")]
    public List<MerchantDefinedInformation>? MerchantDefinedInformation { get; set; }

    [JsonProperty("agreementInformation")]
    public CreateSessionRequestAgreementInformation? AgreementInformation { get; set; }

    [JsonProperty("travelInformation")]
    public CreateSessionRequestTravelInformation? TravelInformation { get; set; }
}
