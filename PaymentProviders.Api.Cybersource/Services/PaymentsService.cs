using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class PaymentsService
{
    private readonly CybersourceTransport _transport;

    internal PaymentsService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<CreatePaymentResponse>> CreatePaymentAsync(CreatePaymentRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.CreatePayment(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<IncrementAuthResponse>> IncrementAuthAsync(string id, IncrementAuthRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.IncrementAuth(id, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<RefreshPaymentStatusResponse>> RefreshPaymentStatusAsync(string id, RefreshPaymentStatusRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.RefreshPaymentStatus(id, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<CreateOrderRequestResponse>> CreateOrderRequestAsync(string id, CreateOrderRequestRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.CreateOrderRequest(id, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<CreateSessionRequestResponse>> CreateSessionRequestAsync(CreateSessionRequestRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.CreateSessionRequest(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<UpdateSessionRequestResponse>> UpdateSessionRequestAsync(string id, CreateSessionRequestRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.UpdateSessionRequest(id, request, _transport.Headers(requestOptions), cancellationToken));
}
