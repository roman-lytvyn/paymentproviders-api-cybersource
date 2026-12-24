using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOfferRequest
{
    [JsonProperty("clientReferenceInformation")]
    public CreateOfferClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public CreateOfferPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("orderInformation")]
    public CreateOfferOrderInformation? OrderInformation { get; set; }

    [JsonProperty("pointOfSaleInformation")]
    public CreateOfferPointOfSaleInformation? PointOfSaleInformation { get; set; }
}
