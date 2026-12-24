using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class TransactionQueriesService
{
    private readonly CybersourceTransport _transport;

    internal TransactionQueriesService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<CreateQueryApiResponse>> CreateQueryApiAsync(string id, CreateQueryApiRequest request, TransactionQueriesCreateQueryApiOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionQueriesApi.CreateQueryApi(id, request, CybersourceQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
