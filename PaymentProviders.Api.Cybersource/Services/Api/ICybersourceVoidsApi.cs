using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceVoidsApi
{
    [Post("/pts/v2/payments/{id}/voids")]
    Task<ApiResponse<VoidPaymentResponse>> VoidPayment(string id, [Body] VoidPaymentRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/pts/v2/captures/{id}/voids")]
    Task<ApiResponse<VoidCaptureResponse>> VoidCapture(string id, [Body] VoidPaymentRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/pts/v2/refunds/{id}/voids")]
    Task<ApiResponse<VoidRefundResponse>> VoidRefund(string id, [Body] VoidPaymentRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/pts/v2/credits/{id}/voids")]
    Task<ApiResponse<VoidCreditResponse>> VoidCredit(string id, [Body] VoidPaymentRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/pts/v2/voids")]
    Task<ApiResponse<MitVoidResponse>> MitVoid([Body] MitVoidRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
