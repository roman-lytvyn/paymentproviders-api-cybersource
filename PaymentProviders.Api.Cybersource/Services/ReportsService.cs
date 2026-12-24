using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class ReportsService
{
    private readonly CybersourceTransport _transport;

    internal ReportsService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<SearchReportsResponse>> SearchReportsAsync(string startTime, string endTime, string timeQueryType, ReportsSearchReportsOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReportsApi.SearchReports(CybersourceQuery.From(options?.ToQuery()).Add("startTime", startTime).Add("endTime", endTime).Add("timeQueryType", timeQueryType).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse> CreateReportAsync(CreateReportRequest request, ReportsCreateReportOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.ReportsApi.CreateReport(request, CybersourceQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<GetReportByReportIdResponse>> GetReportByReportIdAsync(string reportId, ReportsGetReportByReportIdOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReportsApi.GetReportByReportId(reportId, CybersourceQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
