using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class TransactionSearchService
{
    private readonly CybersourceTransport _transport;

    internal TransactionSearchService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<CreateSearchResponse>> CreateSearchAsync(CreateSearchRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionSearchApi.CreateSearch(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<CreateSearchResponse>> GetSearchAsync(string searchId, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionSearchApi.GetSearch(searchId, _transport.Headers(requestOptions), cancellationToken));
}
