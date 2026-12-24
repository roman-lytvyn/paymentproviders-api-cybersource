using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceInvoicesApi
{
    [Get("/invoicing/v2/invoices")]
    Task<ApiResponse<GetAllInvoicesResponse>> GetAllInvoices([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/invoicing/v2/invoices")]
    Task<ApiResponse<CreateInvoiceResponse>> CreateInvoice([Body] CreateInvoiceRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/invoicing/v2/invoices/{id}")]
    Task<ApiResponse<GetInvoiceResponse>> GetInvoice(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/invoicing/v2/invoices/{id}")]
    Task<ApiResponse<UpdateInvoiceResponse>> UpdateInvoice(string id, [Body] UpdateInvoiceRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/invoicing/v2/invoices/{id}/delivery")]
    Task<ApiResponse<PerformSendActionResponse>> PerformSendAction(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/invoicing/v2/invoices/{id}/cancelation")]
    Task<ApiResponse<PerformCancelActionResponse>> PerformCancelAction(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/invoicing/v2/invoices/{id}/publication")]
    Task<ApiResponse<PerformPublishActionResponse>> PerformPublishAction(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
