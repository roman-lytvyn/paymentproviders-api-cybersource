using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceReversalsApi
{
    [Post("/pts/v2/payments/{id}/reversals")]
    Task<ApiResponse<AuthReversalResponse>> AuthReversal(string id, [Body] AuthReversalRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/pts/v2/reversals")]
    Task<ApiResponse<MitReversalResponse>> MitReversal([Body] MitReversalRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
