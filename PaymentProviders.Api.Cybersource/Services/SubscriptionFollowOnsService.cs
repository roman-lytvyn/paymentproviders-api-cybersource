using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class SubscriptionFollowOnsService
{
    private readonly CybersourceTransport _transport;

    internal SubscriptionFollowOnsService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<GetFollowOnSubscriptionResponse>> GetFollowOnSubscriptionAsync(string requestId, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionFollowOnsApi.GetFollowOnSubscription(requestId, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<CreateSubscriptionResponse>> CreateFollowOnSubscriptionAsync(string requestId, CreateFollowOnSubscriptionRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionFollowOnsApi.CreateFollowOnSubscription(requestId, request, _transport.Headers(requestOptions), cancellationToken));
}
