using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class TaxesService
{
    private readonly CybersourceTransport _transport;

    internal TaxesService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<CalculateTaxResponse>> CalculateTaxAsync(CalculateTaxRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TaxesApi.CalculateTax(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<VoidTaxResponse>> VoidTaxAsync(string id, VoidTaxRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TaxesApi.VoidTax(id, request, _transport.Headers(requestOptions), cancellationToken));
}
