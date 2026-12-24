using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceForeignExchangeRatesApi
{
    [Post("/pts/v2/payouts/fx-rates")]
    Task<ApiResponse<CreateFxRatesResponse>> CreateFxRates([Body] CreateFxRatesRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
