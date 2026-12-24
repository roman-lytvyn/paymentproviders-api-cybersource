using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class SubscriptionsIdPaymentsPutRequest
{
    [JsonProperty("billingCyclesToSkip")]
    public List<long>? BillingCyclesToSkip { get; set; }
}
