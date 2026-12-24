using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class CustomersService
{
    private readonly CybersourceTransport _transport;

    internal CustomersService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<TokenizeTokenInformationCustomer>> PostCustomerAsync(PostCustomerRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.PostCustomer(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<TokenizeTokenInformationCustomer>> GetCustomerAsync(string customerId, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.GetCustomer(customerId, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<TokenizeTokenInformationCustomer>> PatchCustomerAsync(string customerId, PostCustomerRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.PatchCustomer(customerId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse> DeleteCustomerAsync(string customerId, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.CustomersApi.DeleteCustomer(customerId, _transport.Headers(requestOptions), cancellationToken));
}
