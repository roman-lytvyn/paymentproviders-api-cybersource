using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceTransactionDetailsApi
{
    [Get("/tss/v2/transactions/{id}")]
    Task<ApiResponse<GetTransactionResponse>> GetTransaction(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
