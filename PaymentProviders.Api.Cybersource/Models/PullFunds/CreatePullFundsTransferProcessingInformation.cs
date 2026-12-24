using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePullFundsTransferProcessingInformation
{
    [JsonProperty("commerceIndicator")]
    public string? CommerceIndicator { get; set; }

    [JsonProperty("fundingOptions")]
    public ProcessingInformationFundingOptions? FundingOptions { get; set; }

    [JsonProperty("recurringOptions")]
    public CreatePullFundsTransferProcessingInformationRecurringOptions? RecurringOptions { get; set; }

    [JsonProperty("businessApplicationId")]
    public string? BusinessApplicationId { get; set; }

    [JsonProperty("purposeOfPayment")]
    public string? PurposeOfPayment { get; set; }

    [JsonProperty("payoutsOptions")]
    public CreatePullFundsTransferProcessingInformationPayoutsOptions? PayoutsOptions { get; set; }

    [JsonProperty("languageCode")]
    public string? LanguageCode { get; set; }

    [JsonProperty("accountVerificationCode")]
    public List<string>? AccountVerificationCode { get; set; }
}
