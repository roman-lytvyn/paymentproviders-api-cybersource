using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceWebhookSetupApi
{
    [Post("/kms/egress/v2/keys-sym")]
    Task<ApiResponse<SaveSymEgressKeyResponse>> SaveSymEgressKey([Body] SaveSymEgressKeyRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/notification-subscriptions/v2/products/{organizationId}")]
    Task<ApiResponse<List<FindProductsToSubscribeResult>>> FindProductsToSubscribe(string organizationId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/notification-subscriptions/v2/webhooks")]
    Task<ApiResponse<CreateWebhookSubscriptionResponse>> CreateWebhookSubscription([Body] CreateWebhookSubscriptionRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
