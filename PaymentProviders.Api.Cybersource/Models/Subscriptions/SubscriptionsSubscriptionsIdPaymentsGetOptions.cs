using System.Collections.Generic;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Models;

/// <summary>Optional query parameters of <c>Subscriptions.SubscriptionsIdPaymentsGetAsync</c>.</summary>
public class SubscriptionsSubscriptionsIdPaymentsGetOptions
{
    public long? Offset { get; set; }

    public long? Limit { get; set; }

    public long? ScheduledPaymentsCount { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        CybersourceQuery.From(null)
            .Add("offset", Offset)
            .Add("limit", Limit)
            .Add("scheduledPaymentsCount", ScheduledPaymentsCount)
            .Values;
}
