using System.Collections.Generic;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Models;

/// <summary>Optional query parameters of <c>Subscriptions.GetAllSubscriptionsAsync</c>.</summary>
public class SubscriptionsGetAllSubscriptionsOptions
{
    public long? Offset { get; set; }

    public long? Limit { get; set; }

    public string? Code { get; set; }

    public string? Status { get; set; }

    public string? CustomerId { get; set; }

    public string? ClientReferenceInformationCode { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        CybersourceQuery.From(null)
            .Add("offset", Offset)
            .Add("limit", Limit)
            .Add("code", Code)
            .Add("status", Status)
            .Add("customerId", CustomerId)
            .Add("clientReferenceInformationCode", ClientReferenceInformationCode)
            .Values;
}
