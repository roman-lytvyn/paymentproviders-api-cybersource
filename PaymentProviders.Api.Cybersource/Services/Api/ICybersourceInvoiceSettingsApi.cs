using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cybersource.Models;
using Refit;

namespace PaymentProviders.Api.Cybersource.Services.Api;

internal interface ICybersourceInvoiceSettingsApi
{
    [Get("/invoicing/v2/invoiceSettings")]
    Task<ApiResponse<GetInvoiceSettingsResponse>> GetInvoiceSettings([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/invoicing/v2/invoiceSettings")]
    Task<ApiResponse<UpdateInvoiceSettingsResponse>> UpdateInvoiceSettings([Body] UpdateInvoiceSettingsRequest request, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
