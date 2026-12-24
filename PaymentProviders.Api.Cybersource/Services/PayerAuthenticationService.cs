using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class PayerAuthenticationService
{
    private readonly CybersourceTransport _transport;

    internal PayerAuthenticationService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<PayerAuthSetupResponse>> PayerAuthSetupAsync(PayerAuthSetupRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayerAuthenticationApi.PayerAuthSetup(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<CheckPayerAuthEnrollmentResponse>> CheckPayerAuthEnrollmentAsync(CheckPayerAuthEnrollmentRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayerAuthenticationApi.CheckPayerAuthEnrollment(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<ValidateAuthenticationResultsResponse>> ValidateAuthenticationResultsAsync(ValidateAuthenticationResultsRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayerAuthenticationApi.ValidateAuthenticationResults(request, _transport.Headers(requestOptions), cancellationToken));
}
