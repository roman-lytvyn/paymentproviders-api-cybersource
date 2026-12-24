using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class InvoiceSettingsService
{
    private readonly CybersourceTransport _transport;

    internal InvoiceSettingsService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<GetInvoiceSettingsResponse>> GetInvoiceSettingsAsync(InvoiceSettingsGetInvoiceSettingsOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoiceSettingsApi.GetInvoiceSettings(CybersourceQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<UpdateInvoiceSettingsResponse>> UpdateInvoiceSettingsAsync(UpdateInvoiceSettingsRequest request, InvoiceSettingsUpdateInvoiceSettingsOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoiceSettingsApi.UpdateInvoiceSettings(request, CybersourceQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
