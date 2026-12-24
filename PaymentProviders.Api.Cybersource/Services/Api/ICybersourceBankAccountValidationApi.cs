using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceBankAccountValidationApi
{
    [Post("/bavs/v1/account-validations")]
    Task<ApiResponse<BankAccountValidationRequestResponse>> BankAccountValidationRequest([Body] BankAccountValidationRequestRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
