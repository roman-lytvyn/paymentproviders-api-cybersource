using System.Collections.Generic;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Models;

/// <summary>Optional query parameters of <c>CustomerPaymentInstruments.GetCustomerPaymentInstrumentsListAsync</c>.</summary>
public class CustomerPaymentInstrumentsGetCustomerPaymentInstrumentsListOptions
{
    public long? Offset { get; set; }

    public long? Limit { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        CybersourceQuery.From(null)
            .Add("offset", Offset)
            .Add("limit", Limit)
            .Values;
}
