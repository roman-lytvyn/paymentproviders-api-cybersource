using System.Collections.Generic;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Models;

/// <summary>Optional query parameters of <c>Subscriptions.ActivateSubscriptionAsync</c>.</summary>
public class SubscriptionsActivateSubscriptionOptions
{
    public bool? ProcessMissedPayments { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        CybersourceQuery.From(null)
            .Add("processMissedPayments", ProcessMissedPayments)
            .Values;
}
