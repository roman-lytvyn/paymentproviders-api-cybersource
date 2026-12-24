using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class DecisionManagerService
{
    private readonly CybersourceTransport _transport;

    internal DecisionManagerService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<CreateBundledDecisionManagerCaseResponse>> CreateBundledDecisionManagerCaseAsync(CreateBundledDecisionManagerCaseRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DecisionManagerApi.CreateBundledDecisionManagerCase(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<AddNegativeResponse>> AddNegativeAsync(string type, AddNegativeRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DecisionManagerApi.AddNegative(type, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<ActionDecisionManagerCaseResponse>> ActionDecisionManagerCaseAsync(string id, ActionDecisionManagerCaseRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DecisionManagerApi.ActionDecisionManagerCase(id, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<CommentDecisionManagerCaseResponse>> CommentDecisionManagerCaseAsync(string id, CommentDecisionManagerCaseRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DecisionManagerApi.CommentDecisionManagerCase(id, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<AddNegativeResponse>> FraudUpdateAsync(string id, FraudUpdateRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DecisionManagerApi.FraudUpdate(id, request, _transport.Headers(requestOptions), cancellationToken));
}
