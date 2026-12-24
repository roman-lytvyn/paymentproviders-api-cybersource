using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceCustomerPaymentInstrumentsApi
{
    [Get("/tms/v2/customers/{customerId}/payment-instruments")]
    Task<ApiResponse<GetInstrumentIdentifierPaymentInstrumentsListResponse>> GetCustomerPaymentInstrumentsList(string customerId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/tms/v2/customers/{customerId}/payment-instruments")]
    Task<ApiResponse<PostCustomerPaymentInstrumentResponse>> PostCustomerPaymentInstrument(string customerId, [Body] PostPaymentInstrumentRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/tms/v2/customers/{customerId}/payment-instruments/{paymentInstrumentId}")]
    Task<ApiResponse<PostPaymentInstrumentResponse>> GetCustomerPaymentInstrument(string customerId, string paymentInstrumentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/tms/v2/customers/{customerId}/payment-instruments/{paymentInstrumentId}")]
    Task<ApiResponse<PostPaymentInstrumentResponse>> PatchCustomersPaymentInstrument(string customerId, string paymentInstrumentId, [Body] PostPaymentInstrumentRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/tms/v2/customers/{customerId}/payment-instruments/{paymentInstrumentId}")]
    Task<ApiResponse<string>> DeleteCustomerPaymentInstrument(string customerId, string paymentInstrumentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
