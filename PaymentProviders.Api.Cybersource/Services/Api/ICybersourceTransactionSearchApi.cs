using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceTransactionSearchApi
{
    [Post("/tss/v2/searches")]
    Task<ApiResponse<CreateSearchResponse>> CreateSearch([Body] CreateSearchRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/tss/v2/searches/{searchId}")]
    Task<ApiResponse<CreateSearchResponse>> GetSearch(string searchId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
