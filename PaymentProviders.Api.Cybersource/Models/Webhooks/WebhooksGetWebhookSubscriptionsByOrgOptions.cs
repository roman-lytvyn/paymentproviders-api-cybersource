using System.Collections.Generic;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource.Models;

/// <summary>Optional query parameters of <c>Webhooks.GetWebhookSubscriptionsByOrgAsync</c>.</summary>
public class WebhooksGetWebhookSubscriptionsByOrgOptions
{
    public string? ProductId { get; set; }

    public string? EventType { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        CybersourceQuery.From(null)
            .Add("productId", ProductId)
            .Add("eventType", EventType)
            .Values;
}
