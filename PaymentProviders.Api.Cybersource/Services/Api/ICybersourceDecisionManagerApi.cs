using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceDecisionManagerApi
{
    [Post("/risk/v1/decisions")]
    Task<ApiResponse<CreateBundledDecisionManagerCaseResponse>> CreateBundledDecisionManagerCase([Body] CreateBundledDecisionManagerCaseRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/risk/v1/lists/{type}/entries")]
    Task<ApiResponse<AddNegativeResponse>> AddNegative(string type, [Body] AddNegativeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/risk/v1/decisions/{id}/actions")]
    Task<ApiResponse<ActionDecisionManagerCaseResponse>> ActionDecisionManagerCase(string id, [Body] ActionDecisionManagerCaseRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/risk/v1/decisions/{id}/comments")]
    Task<ApiResponse<CommentDecisionManagerCaseResponse>> CommentDecisionManagerCase(string id, [Body] CommentDecisionManagerCaseRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/risk/v1/decisions/{id}/marking")]
    Task<ApiResponse<AddNegativeResponse>> FraudUpdate(string id, [Body] FraudUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
