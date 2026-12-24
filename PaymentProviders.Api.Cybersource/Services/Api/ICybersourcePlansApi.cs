using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourcePlansApi
{
    [Get("/rbs/v1/plans")]
    Task<ApiResponse<GetPlansResponse>> GetPlans([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/rbs/v1/plans")]
    Task<ApiResponse<CreatePlanResponse>> CreatePlan([Body] CreatePlanRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/rbs/v1/plans/{id}")]
    Task<ApiResponse<GetPlanResponse>> GetPlan(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/rbs/v1/plans/{id}")]
    Task<ApiResponse<UpdatePlanResponse>> UpdatePlan(string id, [Body] UpdatePlanRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/rbs/v1/plans/{id}")]
    Task<ApiResponse<DeletePlanResponse>> DeletePlan(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/rbs/v1/plans/{id}/activate")]
    Task<ApiResponse<ActivatePlanResponse>> ActivatePlan(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/rbs/v1/plans/{id}/deactivate")]
    Task<ApiResponse<ActivatePlanResponse>> DeactivatePlan(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/rbs/v1/plans/code")]
    Task<ApiResponse<GetPlanCodeResponse>> GetPlanCode([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
