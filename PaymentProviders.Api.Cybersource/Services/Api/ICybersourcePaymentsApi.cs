using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourcePaymentsApi
{
    [Post("/pts/v2/payments")]
    Task<ApiResponse<CreatePaymentResponse>> CreatePayment([Body] CreatePaymentRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/pts/v2/payments/{id}")]
    Task<ApiResponse<IncrementAuthResponse>> IncrementAuth(string id, [Body] IncrementAuthRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/pts/v2/refresh-payment-status/{id}")]
    Task<ApiResponse<RefreshPaymentStatusResponse>> RefreshPaymentStatus(string id, [Body] RefreshPaymentStatusRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/pts/v2/payment-references/{id}/intents")]
    Task<ApiResponse<CreateOrderRequestResponse>> CreateOrderRequest(string id, [Body] CreateOrderRequestRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/pts/v2/payment-references")]
    Task<ApiResponse<CreateSessionRequestResponse>> CreateSessionRequest([Body] CreateSessionRequestRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/pts/v2/payment-references/{id}")]
    Task<ApiResponse<UpdateSessionRequestResponse>> UpdateSessionRequest(string id, [Body] CreateSessionRequestRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
