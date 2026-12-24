using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class BillingAgreementsService
{
    private readonly CybersourceTransport _transport;

    internal BillingAgreementsService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<BillingAgreementsRegistrationResponse>> BillingAgreementsRegistrationAsync(BillingAgreementsRegistrationRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingAgreementsApi.BillingAgreementsRegistration(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<BillingAgreementsDeRegistrationResponse>> BillingAgreementsDeRegistrationAsync(string id, BillingAgreementsDeRegistrationRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingAgreementsApi.BillingAgreementsDeRegistration(id, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<BillingAgreementsIntimationResponse>> BillingAgreementsIntimationAsync(string id, BillingAgreementsIntimationRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingAgreementsApi.BillingAgreementsIntimation(id, request, _transport.Headers(requestOptions), cancellationToken));
}
