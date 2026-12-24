using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceReportsApi
{
    [Get("/reporting/v3/reports")]
    Task<ApiResponse<SearchReportsResponse>> SearchReports([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/reporting/v3/reports")]
    Task<ApiResponse<string>> CreateReport([Body] CreateReportRequest request, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/reporting/v3/reports/{reportId}")]
    Task<ApiResponse<GetReportByReportIdResponse>> GetReportByReportId(string reportId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
