using System.Collections.Generic;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Models;

/// <summary>Optional query parameters of <c>Reports.SearchReportsAsync</c>.</summary>
public class ReportsSearchReportsOptions
{
    public string? OrganizationId { get; set; }

    public string? ReportMimeType { get; set; }

    public string? ReportFrequency { get; set; }

    public string? ReportName { get; set; }

    public long? ReportDefinitionId { get; set; }

    public string? ReportStatus { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        CybersourceQuery.From(null)
            .Add("organizationId", OrganizationId)
            .Add("reportMimeType", ReportMimeType)
            .Add("reportFrequency", ReportFrequency)
            .Add("reportName", ReportName)
            .Add("reportDefinitionId", ReportDefinitionId)
            .Add("reportStatus", ReportStatus)
            .Values;
}
