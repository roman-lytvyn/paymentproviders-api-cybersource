using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceBinLookupApi
{
    [Post("/bin/v1/binlookup")]
    Task<ApiResponse<GetAccountInfoResponse>> GetAccountInfo([Body] GetAccountInfoRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
