using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourcePayoutsApi
{
    [Post("/pts/v2/payouts")]
    Task<ApiResponse<OctCreatePaymentResponse>> OctCreatePayment([Body] OctCreatePaymentRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
