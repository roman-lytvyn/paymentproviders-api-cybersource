using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class CapturesService
{
    private readonly CybersourceTransport _transport;

    internal CapturesService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<CapturePaymentResponse>> CapturePaymentAsync(string id, CapturePaymentRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CapturesApi.CapturePayment(id, request, _transport.Headers(requestOptions), cancellationToken));
}
