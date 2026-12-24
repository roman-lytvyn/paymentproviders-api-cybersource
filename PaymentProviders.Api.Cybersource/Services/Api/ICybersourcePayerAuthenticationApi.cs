using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourcePayerAuthenticationApi
{
    [Post("/risk/v1/authentication-setups")]
    Task<ApiResponse<PayerAuthSetupResponse>> PayerAuthSetup([Body] PayerAuthSetupRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/risk/v1/authentications")]
    Task<ApiResponse<CheckPayerAuthEnrollmentResponse>> CheckPayerAuthEnrollment([Body] CheckPayerAuthEnrollmentRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/risk/v1/authentication-results")]
    Task<ApiResponse<ValidateAuthenticationResultsResponse>> ValidateAuthenticationResults([Body] ValidateAuthenticationResultsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
