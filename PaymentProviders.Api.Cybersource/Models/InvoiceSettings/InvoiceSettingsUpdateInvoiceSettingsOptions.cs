using System.Collections.Generic;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Models;

/// <summary>Optional query parameters of <c>InvoiceSettings.UpdateInvoiceSettingsAsync</c>.</summary>
public class InvoiceSettingsUpdateInvoiceSettingsOptions
{
    /// <seealso cref="InvoiceSettingsUpdateInvoiceSettingsProductType"/>
    public string? ProductType { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        CybersourceQuery.From(null)
            .Add("productType", ProductType)
            .Values;
}
