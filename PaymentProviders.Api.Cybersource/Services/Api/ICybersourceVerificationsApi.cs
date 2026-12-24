using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceVerificationsApi
{
    [Post("/risk/v1/address-verifications")]
    Task<ApiResponse<VerifyCustomerAddressResponse>> VerifyCustomerAddress([Body] VerifyCustomerAddressRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/risk/v1/export-compliance-inquiries")]
    Task<ApiResponse<ValidateExportComplianceResponse>> ValidateExportCompliance([Body] ValidateExportComplianceRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
