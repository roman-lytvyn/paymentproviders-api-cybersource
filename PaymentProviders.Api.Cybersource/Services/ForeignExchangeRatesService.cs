using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class ForeignExchangeRatesService
{
    private readonly CybersourceTransport _transport;

    internal ForeignExchangeRatesService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<CreateFxRatesResponse>> CreateFxRatesAsync(CreateFxRatesRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ForeignExchangeRatesApi.CreateFxRates(request, _transport.Headers(requestOptions), cancellationToken));
}
