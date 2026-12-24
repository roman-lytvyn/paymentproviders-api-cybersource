using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class ReportSubscriptionsService
{
    private readonly CybersourceTransport _transport;

    internal ReportSubscriptionsService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<GetAllSubscriptionsResponse2>> GetAllSubscriptionsAsync(ReportSubscriptionsGetAllSubscriptionsOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReportSubscriptionsApi.GetAllSubscriptions(CybersourceQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse> CreateSubscriptionAsync(CreateSubscriptionRequest2 request, ReportSubscriptionsCreateSubscriptionOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.ReportSubscriptionsApi.CreateSubscription(request, CybersourceQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<GetAllSubscriptionsResultSubscriptions>> GetSubscriptionAsync(string reportName, ReportSubscriptionsGetSubscriptionOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReportSubscriptionsApi.GetSubscription(reportName, CybersourceQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse> DeleteSubscriptionAsync(string reportName, ReportSubscriptionsDeleteSubscriptionOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.ReportSubscriptionsApi.DeleteSubscription(reportName, CybersourceQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse> CreateStandardOrClassicSubscriptionAsync(CreateStandardOrClassicSubscriptionRequest request, ReportSubscriptionsCreateStandardOrClassicSubscriptionOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.ReportSubscriptionsApi.CreateStandardOrClassicSubscription(request, CybersourceQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
