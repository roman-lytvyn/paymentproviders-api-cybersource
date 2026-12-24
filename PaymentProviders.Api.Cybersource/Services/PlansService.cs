using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Services;

public sealed partial class PlansService
{
    private readonly CybersourceTransport _transport;

    internal PlansService(CybersourceTransport transport) => _transport = transport;

    public Task<CybersourceResponse<GetPlansResponse>> GetPlansAsync(PlansGetPlansOptions? options = null, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlansApi.GetPlans(CybersourceQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<CreatePlanResponse>> CreatePlanAsync(CreatePlanRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlansApi.CreatePlan(request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<GetPlanResponse>> GetPlanAsync(string id, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlansApi.GetPlan(id, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<UpdatePlanResponse>> UpdatePlanAsync(string id, UpdatePlanRequest request, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlansApi.UpdatePlan(id, request, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<DeletePlanResponse>> DeletePlanAsync(string id, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlansApi.DeletePlan(id, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<ActivatePlanResponse>> ActivatePlanAsync(string id, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlansApi.ActivatePlan(id, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<ActivatePlanResponse>> DeactivatePlanAsync(string id, CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlansApi.DeactivatePlan(id, _transport.Headers(requestOptions), cancellationToken));

    public Task<CybersourceResponse<GetPlanCodeResponse>> GetPlanCodeAsync(CybersourceRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlansApi.GetPlanCode(_transport.Headers(requestOptions), cancellationToken));
}
