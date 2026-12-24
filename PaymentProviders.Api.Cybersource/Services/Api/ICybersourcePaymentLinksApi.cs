using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourcePaymentLinksApi
{
    [Get("/ipl/v2/payment-links")]
    Task<ApiResponse<GetAllPaymentLinksResponse>> GetAllPaymentLinks([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/ipl/v2/payment-links")]
    Task<ApiResponse<CreatePaymentLinkResponse>> CreatePaymentLink([Body] CreatePaymentLinkRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/ipl/v2/payment-links/{id}")]
    Task<ApiResponse<GetPaymentLinkResponse>> GetPaymentLink(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/ipl/v2/payment-links/{id}")]
    Task<ApiResponse<UpdatePaymentLinkResponse>> UpdatePaymentLink(string id, [Body] UpdatePaymentLinkRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
