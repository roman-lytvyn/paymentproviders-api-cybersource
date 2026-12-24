using System.Collections.Generic;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Models;

/// <summary>Optional query parameters of <c>InstrumentIdentifiers.PatchInstrumentIdentifierAsync</c>.</summary>
public class InstrumentIdentifiersPatchInstrumentIdentifierOptions
{
    public bool? RetrieveBinDetails { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        CybersourceQuery.From(null)
            .Add("retrieveBinDetails", RetrieveBinDetails)
            .Values;
}
