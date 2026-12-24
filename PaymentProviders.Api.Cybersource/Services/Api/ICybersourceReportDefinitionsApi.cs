using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceReportDefinitionsApi
{
    [Get("/reporting/v3/report-definitions/{reportDefinitionName}")]
    Task<ApiResponse<GetResourceInfoByReportDefinitionResponse>> GetResourceInfoByReportDefinition(string reportDefinitionName, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/reporting/v3/report-definitions")]
    Task<ApiResponse<GetResourceV2InfoResponse>> GetResourceV2Info([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
