using System.Collections.Generic;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Models;

/// <summary>Optional query parameters of <c>InvoiceSettings.GetInvoiceSettingsAsync</c>.</summary>
public class InvoiceSettingsGetInvoiceSettingsOptions
{
    /// <seealso cref="InvoiceSettingsGetInvoiceSettingsProductType"/>
    public string? ProductType { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        CybersourceQuery.From(null)
            .Add("productType", ProductType)
            .Values;
}
