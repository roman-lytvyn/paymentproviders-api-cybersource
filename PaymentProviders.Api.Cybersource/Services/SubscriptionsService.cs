using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class SubscriptionsService
{
    private readonly CybersourceTransport _transport;

    internal SubscriptionsService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<GetAllSubscriptionsResponse>> GetAllSubscriptionsAsync(SubscriptionsGetAllSubscriptionsOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.GetAllSubscriptions(CybersourceQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<CreateSubscriptionResponse>> CreateSubscriptionAsync(CreateSubscriptionRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.CreateSubscription(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<GetSubscriptionResponse>> GetSubscriptionAsync(string id, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.GetSubscription(id, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<UpdateSubscriptionResponse>> UpdateSubscriptionAsync(string id, UpdateSubscriptionRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.UpdateSubscription(id, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<CancelSubscriptionResponse>> CancelSubscriptionAsync(string id, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.CancelSubscription(id, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<SuspendSubscriptionResponse>> SuspendSubscriptionAsync(string id, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.SuspendSubscription(id, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<ActivateSubscriptionResponse>> ActivateSubscriptionAsync(string id, SubscriptionsActivateSubscriptionOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.ActivateSubscription(id, CybersourceQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<GetSubscriptionCodeResponse>> GetSubscriptionCodeAsync(CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.GetSubscriptionCode(_transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<SubscriptionsIdPaymentsGetResponse>> SubscriptionsIdPaymentsGetAsync(string id, SubscriptionsSubscriptionsIdPaymentsGetOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.SubscriptionsIdPaymentsGet(id, CybersourceQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<SubscriptionsIdPaymentsPutResponse>> SubscriptionsIdPaymentsPutAsync(string id, SubscriptionsIdPaymentsPutRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.SubscriptionsIdPaymentsPut(id, request, _transport.Headers(requestOptions), cancellationToken));
}
