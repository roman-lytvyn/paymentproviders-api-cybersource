using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceCustomersApi
{
    [Post("/tms/v2/customers")]
    Task<ApiResponse<TokenizeTokenInformationCustomer>> PostCustomer([Body] PostCustomerRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/tms/v2/customers/{customerId}")]
    Task<ApiResponse<TokenizeTokenInformationCustomer>> GetCustomer(string customerId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/tms/v2/customers/{customerId}")]
    Task<ApiResponse<TokenizeTokenInformationCustomer>> PatchCustomer(string customerId, [Body] PostCustomerRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/tms/v2/customers/{customerId}")]
    Task<ApiResponse<string>> DeleteCustomer(string customerId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
