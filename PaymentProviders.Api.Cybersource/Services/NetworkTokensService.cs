using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class NetworkTokensService
{
    private readonly CybersourceTransport _transport;

    internal NetworkTokensService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<PostTokenizedCardResponse>> PostTokenizedCardAsync(PostTokenizedCardRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.NetworkTokensApi.PostTokenizedCard(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<PostTokenizedCardResponse>> GetTokenizedCardAsync(string tokenizedCardId, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.NetworkTokensApi.GetTokenizedCard(tokenizedCardId, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse> PostTokenizedCardDeleteAsync(string tokenizedCardId, PostTokenizedCardDeleteRequest? request = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.NetworkTokensApi.PostTokenizedCardDelete(tokenizedCardId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<PostTokenPaymentCredentialsV3Response>> PostTokenPaymentCredentialsV3Async(string tokenId, PostTokenPaymentCredentialsV3Request request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.NetworkTokensApi.PostTokenPaymentCredentialsV3(tokenId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse> PostTokenPaymentCredentialsAsync(string tokenId, PostTokenPaymentCredentialsV3Request request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.NetworkTokensApi.PostTokenPaymentCredentials(tokenId, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<GetCardArtAssetResponse>> GetCardArtAssetAsync(string instrumentIdentifierId, string tokenProvider, string assetType, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.NetworkTokensApi.GetCardArtAsset(instrumentIdentifierId, tokenProvider, assetType, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse> PostIssuerLifeCycleSimulationAsync(string tokenizedCardId, PostIssuerLifeCycleSimulationRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.NetworkTokensApi.PostIssuerLifeCycleSimulation(tokenizedCardId, request, _transport.Headers(requestOptions), cancellationToken));
}
