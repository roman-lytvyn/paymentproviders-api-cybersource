using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class InstrumentIdentifiersService
{
    private readonly CybersourceTransport _transport;

    internal InstrumentIdentifiersService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<PostInstrumentIdentifierResponse>> PostInstrumentIdentifierAsync(PostInstrumentIdentifierRequest request, InstrumentIdentifiersPostInstrumentIdentifierOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InstrumentIdentifiersApi.PostInstrumentIdentifier(request, CybersourceQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<PostInstrumentIdentifierResponse>> GetInstrumentIdentifierAsync(string instrumentIdentifierId, InstrumentIdentifiersGetInstrumentIdentifierOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InstrumentIdentifiersApi.GetInstrumentIdentifier(instrumentIdentifierId, CybersourceQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<PostInstrumentIdentifierResponse>> PatchInstrumentIdentifierAsync(string instrumentIdentifierId, PostInstrumentIdentifierRequest request, InstrumentIdentifiersPatchInstrumentIdentifierOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InstrumentIdentifiersApi.PatchInstrumentIdentifier(instrumentIdentifierId, request, CybersourceQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse> DeleteInstrumentIdentifierAsync(string instrumentIdentifierId, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.InstrumentIdentifiersApi.DeleteInstrumentIdentifier(instrumentIdentifierId, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<GetInstrumentIdentifierPaymentInstrumentsListResponse>> GetInstrumentIdentifierPaymentInstrumentsListAsync(string instrumentIdentifierId, InstrumentIdentifiersGetInstrumentIdentifierPaymentInstrumentsListOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InstrumentIdentifiersApi.GetInstrumentIdentifierPaymentInstrumentsList(instrumentIdentifierId, CybersourceQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse> PostInstrumentIdentifierEnrollmentAsync(string instrumentIdentifierId, PostInstrumentIdentifierRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.InstrumentIdentifiersApi.PostInstrumentIdentifierEnrollment(instrumentIdentifierId, request, _transport.Headers(requestOptions), cancellationToken));
}
