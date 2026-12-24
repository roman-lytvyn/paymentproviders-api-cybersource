using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourcePullFundsApi
{
    [Post("/pts/v1/pull-funds-transfer")]
    Task<ApiResponse<CreatePullFundsTransferResponse>> CreatePullFundsTransfer([Body] CreatePullFundsTransferRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/pts/v1/pull-funds-transfer/{id}/reversal")]
    Task<ApiResponse<CreatePullFundsReversalResponse>> CreatePullFundsReversal(string id, [Body] CreatePullFundsReversalRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/pts/v1/pull-funds-transfer/{id}/refund")]
    Task<ApiResponse<CreatePullFundsRefundResponse>> CreatePullFundsRefund(string id, [Body] CreatePullFundsRefundRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
