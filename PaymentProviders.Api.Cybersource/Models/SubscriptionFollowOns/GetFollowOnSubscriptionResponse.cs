using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetFollowOnSubscriptionResponse
{
    [JsonProperty("_links")]
    public GetFollowOnSubscriptionResultLinks? Links { get; set; }

    [JsonProperty("buyerInformation")]
    public GetFollowOnSubscriptionResultBuyerInformation? BuyerInformation { get; set; }

    [JsonProperty("paymentInstrument")]
    public GetFollowOnSubscriptionResultPaymentInstrument? PaymentInstrument { get; set; }

    [JsonProperty("shippingAddress")]
    public GetFollowOnSubscriptionResultShippingAddress? ShippingAddress { get; set; }
}
