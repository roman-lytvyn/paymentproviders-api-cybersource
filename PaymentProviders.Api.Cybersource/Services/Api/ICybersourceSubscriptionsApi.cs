using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceSubscriptionsApi
{
    [Get("/rbs/v1/subscriptions")]
    Task<ApiResponse<GetAllSubscriptionsResponse>> GetAllSubscriptions([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/rbs/v1/subscriptions")]
    Task<ApiResponse<CreateSubscriptionResponse>> CreateSubscription([Body] CreateSubscriptionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/rbs/v1/subscriptions/{id}")]
    Task<ApiResponse<GetSubscriptionResponse>> GetSubscription(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/rbs/v1/subscriptions/{id}")]
    Task<ApiResponse<UpdateSubscriptionResponse>> UpdateSubscription(string id, [Body] UpdateSubscriptionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/rbs/v1/subscriptions/{id}/cancel")]
    Task<ApiResponse<CancelSubscriptionResponse>> CancelSubscription(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/rbs/v1/subscriptions/{id}/suspend")]
    Task<ApiResponse<SuspendSubscriptionResponse>> SuspendSubscription(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/rbs/v1/subscriptions/{id}/activate")]
    Task<ApiResponse<ActivateSubscriptionResponse>> ActivateSubscription(string id, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/rbs/v1/subscriptions/code")]
    Task<ApiResponse<GetSubscriptionCodeResponse>> GetSubscriptionCode([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/rbs/v1/subscriptions/{id}/payments")]
    Task<ApiResponse<SubscriptionsIdPaymentsGetResponse>> SubscriptionsIdPaymentsGet(string id, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/rbs/v1/subscriptions/{id}/payments")]
    Task<ApiResponse<SubscriptionsIdPaymentsPutResponse>> SubscriptionsIdPaymentsPut(string id, [Body] SubscriptionsIdPaymentsPutRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
