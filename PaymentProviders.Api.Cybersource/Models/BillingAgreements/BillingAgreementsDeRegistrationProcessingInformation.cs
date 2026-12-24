using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsDeRegistrationProcessingInformation
{
    [JsonProperty("commerceIndicator")]
    public string? CommerceIndicator { get; set; }

    [JsonProperty("paymentCompletionTimeout")]
    public string? PaymentCompletionTimeout { get; set; }

    [JsonProperty("actionList")]
    public List<string>? ActionList { get; set; }
}
