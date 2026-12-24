using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceTokensApi
{
    [Post("/tms/v2/tokenize")]
    Task<ApiResponse<TokenizeResponse>> Tokenize([Body] TokenizeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
