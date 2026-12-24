using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceSubscriptionFollowOnsApi
{
    [Get("/rbs/v1/subscriptions/follow-ons/{requestId}")]
    Task<ApiResponse<GetFollowOnSubscriptionResponse>> GetFollowOnSubscription(string requestId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/rbs/v1/subscriptions/follow-ons/{requestId}")]
    Task<ApiResponse<CreateSubscriptionResponse>> CreateFollowOnSubscription(string requestId, [Body] CreateFollowOnSubscriptionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
