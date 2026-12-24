using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class VerificationsService
{
    private readonly CybersourceTransport _transport;

    internal VerificationsService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<VerifyCustomerAddressResponse>> VerifyCustomerAddressAsync(VerifyCustomerAddressRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VerificationsApi.VerifyCustomerAddress(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<ValidateExportComplianceResponse>> ValidateExportComplianceAsync(ValidateExportComplianceRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VerificationsApi.ValidateExportCompliance(request, _transport.Headers(requestOptions), cancellationToken));
}
