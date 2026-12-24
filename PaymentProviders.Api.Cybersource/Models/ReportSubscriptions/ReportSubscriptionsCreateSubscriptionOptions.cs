using System.Collections.Generic;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Models;

/// <summary>Optional query parameters of <c>ReportSubscriptions.CreateSubscriptionAsync</c>.</summary>
public class ReportSubscriptionsCreateSubscriptionOptions
{
    public string? OrganizationId { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        CybersourceQuery.From(null)
            .Add("organizationId", OrganizationId)
            .Values;
}
