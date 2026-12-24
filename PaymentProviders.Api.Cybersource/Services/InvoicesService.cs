using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class InvoicesService
{
    private readonly CybersourceTransport _transport;

    internal InvoicesService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<GetAllInvoicesResponse>> GetAllInvoicesAsync(long offset, long limit, InvoicesGetAllInvoicesOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.GetAllInvoices(CybersourceQuery.From(options?.ToQuery()).Add("offset", offset).Add("limit", limit).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<CreateInvoiceResponse>> CreateInvoiceAsync(CreateInvoiceRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.CreateInvoice(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<GetInvoiceResponse>> GetInvoiceAsync(string id, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.GetInvoice(id, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<UpdateInvoiceResponse>> UpdateInvoiceAsync(string id, UpdateInvoiceRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.UpdateInvoice(id, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<PerformSendActionResponse>> PerformSendActionAsync(string id, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.PerformSendAction(id, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<PerformCancelActionResponse>> PerformCancelActionAsync(string id, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.PerformCancelAction(id, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<PerformPublishActionResponse>> PerformPublishActionAsync(string id, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.PerformPublishAction(id, _transport.Headers(requestOptions), cancellationToken));
}
