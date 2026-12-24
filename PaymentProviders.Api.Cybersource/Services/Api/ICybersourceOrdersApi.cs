using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceOrdersApi
{
    [Post("/pts/v2/intents")]
    Task<ApiResponse<CreateOrderResponse>> CreateOrder([Body] CreateOrderRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/pts/v2/intents/{id}")]
    Task<ApiResponse<UpdateOrderResponse>> UpdateOrder(string id, [Body] UpdateOrderRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
