using System.Collections.Generic;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Models;

/// <summary>Optional query parameters of <c>Invoices.GetAllInvoicesAsync</c>.</summary>
public class InvoicesGetAllInvoicesOptions
{
    public string? Status { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        CybersourceQuery.From(null)
            .Add("status", Status)
            .Values;
}
