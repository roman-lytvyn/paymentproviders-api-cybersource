using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class WebhooksService
{
    private readonly CybersourceTransport _transport;

    internal WebhooksService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<List<GetWebhookSubscriptionsByOrgResult>>> GetWebhookSubscriptionsByOrgAsync(string organizationId, WebhooksGetWebhookSubscriptionsByOrgOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.GetWebhookSubscriptionsByOrg(CybersourceQuery.From(options?.ToQuery()).Add("organizationId", organizationId).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<GetWebhookSubscriptionByIdResponse>> GetWebhookSubscriptionByIdAsync(string webhookId, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.GetWebhookSubscriptionById(webhookId, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<UpdateWebhookSubscriptionResponse>> UpdateWebhookSubscriptionAsync(string webhookId, UpdateWebhookSubscriptionRequest? request = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.UpdateWebhookSubscription(webhookId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse> DeleteWebhookSubscriptionAsync(string webhookId, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.WebhooksApi.DeleteWebhookSubscription(webhookId, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<TestWebhookSubscriptionResponse>> TestWebhookSubscriptionAsync(string webhookId, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.TestWebhookSubscription(webhookId, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<SaveAsymEgressKeyResponse>> SaveAsymEgressKeyAsync(SaveAsymEgressKeyRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.SaveAsymEgressKey(request, _transport.Headers(requestOptions), cancellationToken));
}
