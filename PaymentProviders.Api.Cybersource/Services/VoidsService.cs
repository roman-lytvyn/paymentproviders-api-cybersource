using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class VoidsService
{
    private readonly CybersourceTransport _transport;

    internal VoidsService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<VoidPaymentResponse>> VoidPaymentAsync(string id, VoidPaymentRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VoidsApi.VoidPayment(id, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<VoidCaptureResponse>> VoidCaptureAsync(string id, VoidPaymentRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VoidsApi.VoidCapture(id, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<VoidRefundResponse>> VoidRefundAsync(string id, VoidPaymentRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VoidsApi.VoidRefund(id, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<VoidCreditResponse>> VoidCreditAsync(string id, VoidPaymentRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VoidsApi.VoidCredit(id, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<MitVoidResponse>> MitVoidAsync(MitVoidRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VoidsApi.MitVoid(request, _transport.Headers(requestOptions), cancellationToken));
}
