using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class ReportDefinitionsService
{
    private readonly CybersourceTransport _transport;

    internal ReportDefinitionsService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<GetResourceInfoByReportDefinitionResponse>> GetResourceInfoByReportDefinitionAsync(string reportDefinitionName, ReportDefinitionsGetResourceInfoByReportDefinitionOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReportDefinitionsApi.GetResourceInfoByReportDefinition(reportDefinitionName, CybersourceQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<GetResourceV2InfoResponse>> GetResourceV2InfoAsync(ReportDefinitionsGetResourceV2InfoOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReportDefinitionsApi.GetResourceV2Info(CybersourceQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
