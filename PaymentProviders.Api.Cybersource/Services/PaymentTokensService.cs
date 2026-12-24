using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class PaymentTokensService
{
    private readonly CybersourceTransport _transport;

    internal PaymentTokensService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<RetrieveOrDeletePaymentTokenResponse>> RetrieveOrDeletePaymentTokenAsync(RetrieveOrDeletePaymentTokenRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentTokensApi.RetrieveOrDeletePaymentToken(request, _transport.Headers(requestOptions), cancellationToken));
}
