using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class WebhookSetupService
{
    private readonly CybersourceTransport _transport;

    internal WebhookSetupService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<SaveSymEgressKeyResponse>> SaveSymEgressKeyAsync(SaveSymEgressKeyRequest? request = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhookSetupApi.SaveSymEgressKey(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<List<FindProductsToSubscribeResult>>> FindProductsToSubscribeAsync(string organizationId, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhookSetupApi.FindProductsToSubscribe(organizationId, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<CreateWebhookSubscriptionResponse>> CreateWebhookSubscriptionAsync(CreateWebhookSubscriptionRequest? request = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhookSetupApi.CreateWebhookSubscription(request, _transport.Headers(requestOptions), cancellationToken));
}
