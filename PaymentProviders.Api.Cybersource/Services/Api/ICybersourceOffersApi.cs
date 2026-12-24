using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceOffersApi
{
    [Post("/vas/v1/currencyconversion")]
    Task<ApiResponse<CreateOfferResponse>> CreateOffer([Body] CreateOfferRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/vas/v1/currencyconversion/{id}")]
    Task<ApiResponse<GetOfferResponse>> GetOffer(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
