using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceReportSubscriptionsApi
{
    [Get("/reporting/v3/report-subscriptions")]
    Task<ApiResponse<GetAllSubscriptionsResponse2>> GetAllSubscriptions([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/reporting/v3/report-subscriptions")]
    Task<ApiResponse<string>> CreateSubscription([Body] CreateSubscriptionRequest2 request, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/reporting/v3/report-subscriptions/{reportName}")]
    Task<ApiResponse<GetAllSubscriptionsResultSubscriptions>> GetSubscription(string reportName, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/reporting/v3/report-subscriptions/{reportName}")]
    Task<ApiResponse<string>> DeleteSubscription(string reportName, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/reporting/v3/predefined-report-subscriptions")]
    Task<ApiResponse<string>> CreateStandardOrClassicSubscription([Body] CreateStandardOrClassicSubscriptionRequest request, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
