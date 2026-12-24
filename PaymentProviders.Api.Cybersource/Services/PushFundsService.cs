using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class PushFundsService
{
    private readonly CybersourceTransport _transport;

    internal PushFundsService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<CreatePushFundsTransferResponse>> CreatePushFundsTransferAsync(CreatePushFundsTransferRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PushFundsApi.CreatePushFundsTransfer(request, _transport.Headers(requestOptions), cancellationToken));
}
