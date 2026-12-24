using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceCustomerShippingAddressesApi
{
    [Get("/tms/v2/customers/{customerId}/shipping-addresses")]
    Task<ApiResponse<GetCustomerShippingAddressesListResponse>> GetCustomerShippingAddressesList(string customerId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/tms/v2/customers/{customerId}/shipping-addresses")]
    Task<ApiResponse<TokenizeTokenInformationShippingAddress>> PostCustomerShippingAddress(string customerId, [Body] PostCustomerShippingAddressRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/tms/v2/customers/{customerId}/shipping-addresses/{shippingAddressId}")]
    Task<ApiResponse<TokenizeTokenInformationShippingAddress>> GetCustomerShippingAddress(string customerId, string shippingAddressId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/tms/v2/customers/{customerId}/shipping-addresses/{shippingAddressId}")]
    Task<ApiResponse<TokenizeTokenInformationShippingAddress>> PatchCustomersShippingAddress(string customerId, string shippingAddressId, [Body] PostCustomerShippingAddressRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/tms/v2/customers/{customerId}/shipping-addresses/{shippingAddressId}")]
    Task<ApiResponse<string>> DeleteCustomerShippingAddress(string customerId, string shippingAddressId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
