using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class OffersService
{
    private readonly CybersourceTransport _transport;

    internal OffersService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<CreateOfferResponse>> CreateOfferAsync(CreateOfferRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OffersApi.CreateOffer(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<GetOfferResponse>> GetOfferAsync(string id, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OffersApi.GetOffer(id, _transport.Headers(requestOptions), cancellationToken));
}
