using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CalculateTaxRequest
{
    [JsonProperty("clientReferenceInformation")]
    public CalculateTaxClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("taxInformation")]
    public TaxInformation? TaxInformation { get; set; }

    [JsonProperty("orderInformation")]
    public CalculateTaxOrderInformation? OrderInformation { get; set; }

    [JsonProperty("merchantInformation")]
    public CalculateTaxMerchantInformation? MerchantInformation { get; set; }

    [JsonProperty("buyerInformation")]
    public CalculateTaxBuyerInformation? BuyerInformation { get; set; }
}
