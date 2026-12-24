using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceCapturesApi
{
    [Post("/pts/v2/payments/{id}/captures")]
    Task<ApiResponse<CapturePaymentResponse>> CapturePayment(string id, [Body] CapturePaymentRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
