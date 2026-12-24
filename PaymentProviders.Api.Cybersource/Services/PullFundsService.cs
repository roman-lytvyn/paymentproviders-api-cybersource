using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class PullFundsService
{
    private readonly CybersourceTransport _transport;

    internal PullFundsService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<CreatePullFundsTransferResponse>> CreatePullFundsTransferAsync(CreatePullFundsTransferRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PullFundsApi.CreatePullFundsTransfer(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<CreatePullFundsReversalResponse>> CreatePullFundsReversalAsync(string id, CreatePullFundsReversalRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PullFundsApi.CreatePullFundsReversal(id, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<CreatePullFundsRefundResponse>> CreatePullFundsRefundAsync(string id, CreatePullFundsRefundRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PullFundsApi.CreatePullFundsRefund(id, request, _transport.Headers(requestOptions), cancellationToken));
}
