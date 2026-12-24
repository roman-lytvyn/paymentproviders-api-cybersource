using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceTransactionQueriesApi
{
    [Post("/pts/v2/payouts/transaction-query/{id}")]
    Task<ApiResponse<CreateQueryApiResponse>> CreateQueryApi(string id, [Body] CreateQueryApiRequest request, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
