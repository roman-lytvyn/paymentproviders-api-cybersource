using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class PaymentLinksService
{
    private readonly CybersourceTransport _transport;

    internal PaymentLinksService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<GetAllPaymentLinksResponse>> GetAllPaymentLinksAsync(long offset, long limit, PaymentLinksGetAllPaymentLinksOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentLinksApi.GetAllPaymentLinks(CybersourceQuery.From(options?.ToQuery()).Add("offset", offset).Add("limit", limit).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<CreatePaymentLinkResponse>> CreatePaymentLinkAsync(CreatePaymentLinkRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentLinksApi.CreatePaymentLink(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<GetPaymentLinkResponse>> GetPaymentLinkAsync(string id, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentLinksApi.GetPaymentLink(id, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<UpdatePaymentLinkResponse>> UpdatePaymentLinkAsync(string id, UpdatePaymentLinkRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentLinksApi.UpdatePaymentLink(id, request, _transport.Headers(requestOptions), cancellationToken));
}
