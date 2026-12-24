using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceRefundsApi
{
    [Post("/pts/v2/payments/{id}/refunds")]
    Task<ApiResponse<RefundPaymentResponse>> RefundPayment(string id, [Body] RefundPaymentRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/pts/v2/captures/{id}/refunds")]
    Task<ApiResponse<RefundCaptureResponse>> RefundCapture(string id, [Body] RefundPaymentRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
