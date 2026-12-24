using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class SubscriptionPayment
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("paymentType")]
    public string? PaymentType { get; set; }

    [JsonProperty("transactionID")]
    public string? TransactionID { get; set; }

    [JsonProperty("date")]
    public string? Date { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("billingStartDate")]
    public string? BillingStartDate { get; set; }

    [JsonProperty("billingEndDate")]
    public string? BillingEndDate { get; set; }

    [JsonProperty("billingCycle")]
    public string? BillingCycle { get; set; }

    [JsonProperty("paymentNumber")]
    public string? PaymentNumber { get; set; }

    [JsonProperty("billingAmount")]
    public string? BillingAmount { get; set; }

    [JsonProperty("setupFee")]
    public string? SetupFee { get; set; }

    [JsonProperty("surchargeAmount")]
    public string? SurchargeAmount { get; set; }

    [JsonProperty("surchargeDescription")]
    public string? SurchargeDescription { get; set; }

    [JsonProperty("modifiable")]
    public bool? Modifiable { get; set; }
}
