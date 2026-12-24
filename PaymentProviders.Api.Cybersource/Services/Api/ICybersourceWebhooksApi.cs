using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceWebhooksApi
{
    [Get("/notification-subscriptions/v2/webhooks")]
    Task<ApiResponse<List<GetWebhookSubscriptionsByOrgResult>>> GetWebhookSubscriptionsByOrg([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/notification-subscriptions/v2/webhooks/{webhookId}")]
    Task<ApiResponse<GetWebhookSubscriptionByIdResponse>> GetWebhookSubscriptionById(string webhookId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/notification-subscriptions/v2/webhooks/{webhookId}")]
    Task<ApiResponse<UpdateWebhookSubscriptionResponse>> UpdateWebhookSubscription(string webhookId, [Body] UpdateWebhookSubscriptionRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/notification-subscriptions/v2/webhooks/{webhookId}")]
    Task<ApiResponse<string>> DeleteWebhookSubscription(string webhookId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/notification-subscriptions/v1/webhooks/{webhookId}")]
    Task<ApiResponse<TestWebhookSubscriptionResponse>> TestWebhookSubscription(string webhookId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/kms/egress/v2/keys-asym")]
    Task<ApiResponse<SaveAsymEgressKeyResponse>> SaveAsymEgressKey([Body] SaveAsymEgressKeyRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
