using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsRegistrationMerchantInformation
{
    [JsonProperty("merchantDescriptor")]
    public BillingAgreementsRegistrationMerchantInformationMerchantDescriptor? MerchantDescriptor { get; set; }

    [JsonProperty("categoryCode")]
    public long? CategoryCode { get; set; }

    [JsonProperty("administrativeArea")]
    public string? AdministrativeArea { get; set; }

    [JsonProperty("transactionLocalDateTime")]
    public string? TransactionLocalDateTime { get; set; }

    [JsonProperty("cancelUrl")]
    public string? CancelUrl { get; set; }

    [JsonProperty("successUrl")]
    public string? SuccessUrl { get; set; }

    [JsonProperty("failureUrl")]
    public string? FailureUrl { get; set; }
}
