using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceNetworkTokensApi
{
    [Post("/tms/v2/tokenized-cards")]
    Task<ApiResponse<PostTokenizedCardResponse>> PostTokenizedCard([Body] PostTokenizedCardRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/tms/v2/tokenized-cards/{tokenizedCardId}")]
    Task<ApiResponse<PostTokenizedCardResponse>> GetTokenizedCard(string tokenizedCardId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/tms/v2/tokenized-cards/{tokenizedCardId}/delete")]
    Task<ApiResponse<string>> PostTokenizedCardDelete(string tokenizedCardId, [Body] PostTokenizedCardDeleteRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/tms/v3/tokens/{tokenId}/payment-credentials")]
    Task<ApiResponse<PostTokenPaymentCredentialsV3Response>> PostTokenPaymentCredentialsV3(string tokenId, [Body] PostTokenPaymentCredentialsV3Request request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/tms/v2/tokens/{tokenId}/payment-credentials")]
    Task<ApiResponse<string>> PostTokenPaymentCredentials(string tokenId, [Body] PostTokenPaymentCredentialsV3Request request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/tms/v2/tokens/{instrumentIdentifierId}/{tokenProvider}/assets/{assetType}")]
    Task<ApiResponse<GetCardArtAssetResponse>> GetCardArtAsset(string instrumentIdentifierId, string tokenProvider, string assetType, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/tms/v2/tokenized-cards/{tokenizedCardId}/issuer-life-cycle-event-simulations")]
    Task<ApiResponse<string>> PostIssuerLifeCycleSimulation(string tokenizedCardId, [Body] PostIssuerLifeCycleSimulationRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
