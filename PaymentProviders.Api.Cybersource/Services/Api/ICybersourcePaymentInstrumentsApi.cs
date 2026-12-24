using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourcePaymentInstrumentsApi
{
    [Post("/tms/v1/paymentinstruments")]
    Task<ApiResponse<PostPaymentInstrumentResponse>> PostPaymentInstrument([Body] PostPaymentInstrumentRequest request, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/tms/v1/paymentinstruments/{paymentInstrumentId}")]
    Task<ApiResponse<PostPaymentInstrumentResponse>> GetPaymentInstrument(string paymentInstrumentId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/tms/v1/paymentinstruments/{paymentInstrumentId}")]
    Task<ApiResponse<PostPaymentInstrumentResponse>> PatchPaymentInstrument(string paymentInstrumentId, [Body] PostPaymentInstrumentRequest request, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/tms/v1/paymentinstruments/{paymentInstrumentId}")]
    Task<ApiResponse<string>> DeletePaymentInstrument(string paymentInstrumentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
