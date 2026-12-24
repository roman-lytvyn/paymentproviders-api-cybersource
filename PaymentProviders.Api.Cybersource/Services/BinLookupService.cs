using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class BinLookupService
{
    private readonly CybersourceTransport _transport;

    internal BinLookupService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<GetAccountInfoResponse>> GetAccountInfoAsync(GetAccountInfoRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BinLookupApi.GetAccountInfo(request, _transport.Headers(requestOptions), cancellationToken));
}
