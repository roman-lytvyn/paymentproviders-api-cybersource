using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceCreditsApi
{
    [Post("/pts/v2/credits")]
    Task<ApiResponse<CreateCreditResponse>> CreateCredit([Body] CreateCreditRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
