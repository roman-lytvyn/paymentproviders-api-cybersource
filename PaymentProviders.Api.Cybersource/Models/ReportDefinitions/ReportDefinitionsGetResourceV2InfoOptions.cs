using System.Collections.Generic;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Models;

/// <summary>Optional query parameters of <c>ReportDefinitions.GetResourceV2InfoAsync</c>.</summary>
public class ReportDefinitionsGetResourceV2InfoOptions
{
    public string? SubscriptionType { get; set; }

    public string? OrganizationId { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        CybersourceQuery.From(null)
            .Add("subscriptionType", SubscriptionType)
            .Add("organizationId", OrganizationId)
            .Values;
}
