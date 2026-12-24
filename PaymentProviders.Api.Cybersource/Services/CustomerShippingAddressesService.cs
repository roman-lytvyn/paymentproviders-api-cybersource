using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class CustomerShippingAddressesService
{
    private readonly CybersourceTransport _transport;

    internal CustomerShippingAddressesService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<GetCustomerShippingAddressesListResponse>> GetCustomerShippingAddressesListAsync(string customerId, CustomerShippingAddressesGetCustomerShippingAddressesListOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerShippingAddressesApi.GetCustomerShippingAddressesList(customerId, CybersourceQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<TokenizeTokenInformationShippingAddress>> PostCustomerShippingAddressAsync(string customerId, PostCustomerShippingAddressRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerShippingAddressesApi.PostCustomerShippingAddress(customerId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<TokenizeTokenInformationShippingAddress>> GetCustomerShippingAddressAsync(string customerId, string shippingAddressId, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerShippingAddressesApi.GetCustomerShippingAddress(customerId, shippingAddressId, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<TokenizeTokenInformationShippingAddress>> PatchCustomersShippingAddressAsync(string customerId, string shippingAddressId, PostCustomerShippingAddressRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerShippingAddressesApi.PatchCustomersShippingAddress(customerId, shippingAddressId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse> DeleteCustomerShippingAddressAsync(string customerId, string shippingAddressId, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.CustomerShippingAddressesApi.DeleteCustomerShippingAddress(customerId, shippingAddressId, _transport.Headers(requestOptions), cancellationToken));
}
