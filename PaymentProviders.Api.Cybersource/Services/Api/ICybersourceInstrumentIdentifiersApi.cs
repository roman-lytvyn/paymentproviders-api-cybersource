using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceInstrumentIdentifiersApi
{
    [Post("/tms/v1/instrumentidentifiers")]
    Task<ApiResponse<PostInstrumentIdentifierResponse>> PostInstrumentIdentifier([Body] PostInstrumentIdentifierRequest request, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/tms/v1/instrumentidentifiers/{instrumentIdentifierId}")]
    Task<ApiResponse<PostInstrumentIdentifierResponse>> GetInstrumentIdentifier(string instrumentIdentifierId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/tms/v1/instrumentidentifiers/{instrumentIdentifierId}")]
    Task<ApiResponse<PostInstrumentIdentifierResponse>> PatchInstrumentIdentifier(string instrumentIdentifierId, [Body] PostInstrumentIdentifierRequest request, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/tms/v1/instrumentidentifiers/{instrumentIdentifierId}")]
    Task<ApiResponse<string>> DeleteInstrumentIdentifier(string instrumentIdentifierId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/tms/v1/instrumentidentifiers/{instrumentIdentifierId}/paymentinstruments")]
    Task<ApiResponse<GetInstrumentIdentifierPaymentInstrumentsListResponse>> GetInstrumentIdentifierPaymentInstrumentsList(string instrumentIdentifierId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/tms/v1/instrumentidentifiers/{instrumentIdentifierId}/enrollment")]
    Task<ApiResponse<string>> PostInstrumentIdentifierEnrollment(string instrumentIdentifierId, [Body] PostInstrumentIdentifierRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
