using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourcePaymentTokensApi
{
    [Post("/pts/v2/payment-tokens")]
    Task<ApiResponse<RetrieveOrDeletePaymentTokenResponse>> RetrieveOrDeletePaymentToken([Body] RetrieveOrDeletePaymentTokenRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
