using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceBillingAgreementsApi
{
    [Post("/pts/v2/billing-agreements")]
    Task<ApiResponse<BillingAgreementsRegistrationResponse>> BillingAgreementsRegistration([Body] BillingAgreementsRegistrationRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/pts/v2/billing-agreements/{id}")]
    Task<ApiResponse<BillingAgreementsDeRegistrationResponse>> BillingAgreementsDeRegistration(string id, [Body] BillingAgreementsDeRegistrationRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/pts/v2/billing-agreements/{id}/intimations")]
    Task<ApiResponse<BillingAgreementsIntimationResponse>> BillingAgreementsIntimation(string id, [Body] BillingAgreementsIntimationRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
