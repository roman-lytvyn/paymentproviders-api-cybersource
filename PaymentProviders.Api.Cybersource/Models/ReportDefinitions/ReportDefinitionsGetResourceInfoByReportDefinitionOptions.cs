using System.Collections.Generic;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Models;

/// <summary>Optional query parameters of <c>ReportDefinitions.GetResourceInfoByReportDefinitionAsync</c>.</summary>
public class ReportDefinitionsGetResourceInfoByReportDefinitionOptions
{
    public string? SubscriptionType { get; set; }

    public string? ReportMimeType { get; set; }

    public string? OrganizationId { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        CybersourceQuery.From(null)
            .Add("subscriptionType", SubscriptionType)
            .Add("reportMimeType", ReportMimeType)
            .Add("organizationId", OrganizationId)
            .Values;
}
