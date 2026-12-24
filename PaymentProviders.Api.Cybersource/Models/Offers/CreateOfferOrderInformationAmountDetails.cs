using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOfferOrderInformationAmountDetails
{
    [JsonProperty("originalAmount")]
    public string? OriginalAmount { get; set; }

    [JsonProperty("originalCurrency")]
    public string? OriginalCurrency { get; set; }
}
