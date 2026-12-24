using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class ReportDownloadsService
{
    private readonly CybersourceTransport _transport;

    internal ReportDownloadsService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<byte[]>> DownloadReportAsync(string reportDate, string reportName, ReportDownloadsDownloadReportOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendBytesAsync(_transport.ReportDownloadsApi.DownloadReport(CybersourceQuery.From(options?.ToQuery()).Add("reportDate", reportDate).Add("reportName", reportName).Values, _transport.Headers(requestOptions), cancellationToken));
}
