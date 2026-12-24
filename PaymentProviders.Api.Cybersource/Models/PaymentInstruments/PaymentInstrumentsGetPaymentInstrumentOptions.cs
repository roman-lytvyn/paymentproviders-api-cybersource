using System.Collections.Generic;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Models;

/// <summary>Optional query parameters of <c>PaymentInstruments.GetPaymentInstrumentAsync</c>.</summary>
public class PaymentInstrumentsGetPaymentInstrumentOptions
{
    public bool? RetrieveBinDetails { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        CybersourceQuery.From(null)
            .Add("retrieveBinDetails", RetrieveBinDetails)
            .Values;
}
