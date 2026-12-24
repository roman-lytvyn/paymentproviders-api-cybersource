using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class OrdersService
{
    private readonly CybersourceTransport _transport;

    internal OrdersService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<CreateOrderResponse>> CreateOrderAsync(CreateOrderRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.CreateOrder(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<UpdateOrderResponse>> UpdateOrderAsync(string id, UpdateOrderRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.UpdateOrder(id, request, _transport.Headers(requestOptions), cancellationToken));
}
