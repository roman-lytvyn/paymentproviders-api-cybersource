using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class ReversalsService
{
    private readonly CybersourceTransport _transport;

    internal ReversalsService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<AuthReversalResponse>> AuthReversalAsync(string id, AuthReversalRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReversalsApi.AuthReversal(id, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<MitReversalResponse>> MitReversalAsync(MitReversalRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReversalsApi.MitReversal(request, _transport.Headers(requestOptions), cancellationToken));
}
