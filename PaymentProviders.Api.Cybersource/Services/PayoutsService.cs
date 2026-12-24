using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class PayoutsService
{
    private readonly CybersourceTransport _transport;

    internal PayoutsService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<OctCreatePaymentResponse>> OctCreatePaymentAsync(OctCreatePaymentRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayoutsApi.OctCreatePayment(request, _transport.Headers(requestOptions), cancellationToken));
}
