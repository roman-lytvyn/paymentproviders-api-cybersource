using System.Collections.Generic;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Models;

/// <summary>Optional query parameters of <c>TransactionQueries.CreateQueryApiAsync</c>.</summary>
public class TransactionQueriesCreateQueryApiOptions
{
    public long? Limit { get; set; }

    public long? Offset { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        CybersourceQuery.From(null)
            .Add("limit", Limit)
            .Add("offset", Offset)
            .Values;
}
