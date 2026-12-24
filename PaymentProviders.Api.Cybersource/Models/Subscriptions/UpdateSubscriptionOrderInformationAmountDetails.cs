using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class UpdateSubscriptionOrderInformationAmountDetails
{
    [JsonProperty("billingAmount")]
    public string? BillingAmount { get; set; }

    [JsonProperty("setupFee")]
    public string? SetupFee { get; set; }

    [JsonProperty("surcharge")]
    public OrderInformationAmountDetailsSurcharge? Surcharge { get; set; }
}
