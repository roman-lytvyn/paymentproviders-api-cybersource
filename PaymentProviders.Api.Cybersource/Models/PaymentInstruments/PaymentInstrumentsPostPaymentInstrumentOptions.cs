using System.Collections.Generic;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Models;

/// <summary>Optional query parameters of <c>PaymentInstruments.PostPaymentInstrumentAsync</c>.</summary>
public class PaymentInstrumentsPostPaymentInstrumentOptions
{
    public bool? RetrieveBinDetails { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        CybersourceQuery.From(null)
            .Add("retrieveBinDetails", RetrieveBinDetails)
            .Values;
}
