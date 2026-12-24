using System.Collections.Generic;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Models;

/// <summary>Optional query parameters of <c>InstrumentIdentifiers.GetInstrumentIdentifierPaymentInstrumentsListAsync</c>.</summary>
public class InstrumentIdentifiersGetInstrumentIdentifierPaymentInstrumentsListOptions
{
    public bool? RetrieveBinDetails { get; set; }

    public long? Offset { get; set; }

    public long? Limit { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        CybersourceQuery.From(null)
            .Add("retrieveBinDetails", RetrieveBinDetails)
            .Add("offset", Offset)
            .Add("limit", Limit)
            .Values;
}
