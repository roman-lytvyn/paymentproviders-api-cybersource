using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCaseProcessingInformation
{
    [JsonProperty("actionList")]
    public List<string>? ActionList { get; set; }

    [JsonProperty("businessApplicationId")]
    public string? BusinessApplicationId { get; set; }

    [JsonProperty("purposeOfPayment")]
    public string? PurposeOfPayment { get; set; }

    [JsonProperty("preAuthStatus")]
    public string? PreAuthStatus { get; set; }

    [JsonProperty("preAuthResponseCode")]
    public string? PreAuthResponseCode { get; set; }

    [JsonProperty("authorizationOptions")]
    public CreateBundledDecisionManagerCaseProcessingInformationAuthorizationOptions? AuthorizationOptions { get; set; }
}
