using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class CustomerPaymentInstrumentsService
{
    private readonly CybersourceTransport _transport;

    internal CustomerPaymentInstrumentsService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<GetInstrumentIdentifierPaymentInstrumentsListResponse>> GetCustomerPaymentInstrumentsListAsync(string customerId, CustomerPaymentInstrumentsGetCustomerPaymentInstrumentsListOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerPaymentInstrumentsApi.GetCustomerPaymentInstrumentsList(customerId, CybersourceQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<PostCustomerPaymentInstrumentResponse>> PostCustomerPaymentInstrumentAsync(string customerId, PostPaymentInstrumentRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerPaymentInstrumentsApi.PostCustomerPaymentInstrument(customerId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<PostPaymentInstrumentResponse>> GetCustomerPaymentInstrumentAsync(string customerId, string paymentInstrumentId, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerPaymentInstrumentsApi.GetCustomerPaymentInstrument(customerId, paymentInstrumentId, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<PostPaymentInstrumentResponse>> PatchCustomersPaymentInstrumentAsync(string customerId, string paymentInstrumentId, PostPaymentInstrumentRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerPaymentInstrumentsApi.PatchCustomersPaymentInstrument(customerId, paymentInstrumentId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse> DeleteCustomerPaymentInstrumentAsync(string customerId, string paymentInstrumentId, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.CustomerPaymentInstrumentsApi.DeleteCustomerPaymentInstrument(customerId, paymentInstrumentId, _transport.Headers(requestOptions), cancellationToken));
}
