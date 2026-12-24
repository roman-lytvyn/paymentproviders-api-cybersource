using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class BankAccountValidationService
{
    private readonly CybersourceTransport _transport;

    internal BankAccountValidationService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<BankAccountValidationRequestResponse>> BankAccountValidationRequestAsync(BankAccountValidationRequestRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BankAccountValidationApi.BankAccountValidationRequest(request, _transport.Headers(requestOptions), cancellationToken));
}
