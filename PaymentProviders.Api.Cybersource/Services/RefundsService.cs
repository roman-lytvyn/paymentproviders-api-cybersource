using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class RefundsService
{
    private readonly CybersourceTransport _transport;

    internal RefundsService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<RefundPaymentResponse>> RefundPaymentAsync(string id, RefundPaymentRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.RefundPayment(id, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<RefundCaptureResponse>> RefundCaptureAsync(string id, RefundPaymentRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.RefundCapture(id, request, _transport.Headers(requestOptions), cancellationToken));
}
