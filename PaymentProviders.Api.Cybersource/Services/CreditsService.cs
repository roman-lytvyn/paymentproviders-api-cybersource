using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class CreditsService
{
    private readonly CybersourceTransport _transport;

    internal CreditsService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<CreateCreditResponse>> CreateCreditAsync(CreateCreditRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CreditsApi.CreateCredit(request, _transport.Headers(requestOptions), cancellationToken));
}
