using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class TokensService
{
    private readonly CybersourceTransport _transport;

    internal TokensService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<TokenizeResponse>> TokenizeAsync(TokenizeRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TokensApi.Tokenize(request, _transport.Headers(requestOptions), cancellationToken));
}
