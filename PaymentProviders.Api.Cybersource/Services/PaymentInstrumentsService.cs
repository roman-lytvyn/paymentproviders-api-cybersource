using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class PaymentInstrumentsService
{
    private readonly CybersourceTransport _transport;

    internal PaymentInstrumentsService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<PostPaymentInstrumentResponse>> PostPaymentInstrumentAsync(PostPaymentInstrumentRequest request, PaymentInstrumentsPostPaymentInstrumentOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentInstrumentsApi.PostPaymentInstrument(request, CybersourceQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<PostPaymentInstrumentResponse>> GetPaymentInstrumentAsync(string paymentInstrumentId, PaymentInstrumentsGetPaymentInstrumentOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentInstrumentsApi.GetPaymentInstrument(paymentInstrumentId, CybersourceQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<PostPaymentInstrumentResponse>> PatchPaymentInstrumentAsync(string paymentInstrumentId, PostPaymentInstrumentRequest request, PaymentInstrumentsPatchPaymentInstrumentOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentInstrumentsApi.PatchPaymentInstrument(paymentInstrumentId, request, CybersourceQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse> DeletePaymentInstrumentAsync(string paymentInstrumentId, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.PaymentInstrumentsApi.DeletePaymentInstrument(paymentInstrumentId, _transport.Headers(requestOptions), cancellationToken));
}
