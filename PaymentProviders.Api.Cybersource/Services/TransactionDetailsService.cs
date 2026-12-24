using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class TransactionDetailsService
{
    private readonly CybersourceTransport _transport;

    internal TransactionDetailsService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<GetTransactionResponse>> GetTransactionAsync(string id, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionDetailsApi.GetTransaction(id, _transport.Headers(requestOptions), cancellationToken));
}
