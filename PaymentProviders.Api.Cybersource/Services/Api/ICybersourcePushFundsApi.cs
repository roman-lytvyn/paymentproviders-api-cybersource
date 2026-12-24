using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourcePushFundsApi
{
    [Post("/pts/v1/push-funds-transfer")]
    Task<ApiResponse<CreatePushFundsTransferResponse>> CreatePushFundsTransfer([Body] CreatePushFundsTransferRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
