using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceTaxesApi
{
    [Post("/vas/v2/tax")]
    Task<ApiResponse<CalculateTaxResponse>> CalculateTax([Body] CalculateTaxRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/vas/v2/tax/{id}")]
    Task<ApiResponse<VoidTaxResponse>> VoidTax(string id, [Body] VoidTaxRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
