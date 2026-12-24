using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateWebhookSubscriptionRequest
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("organizationId")]
    public string? OrganizationId { get; set; }

    [JsonProperty("products")]
    public List<CreateWebhookSubscriptionProducts>? Products { get; set; }

    [JsonProperty("webhookUrl")]
    public string? WebhookUrl { get; set; }

    [JsonProperty("healthCheckUrl")]
    public string? HealthCheckUrl { get; set; }

    [JsonProperty("retryPolicy")]
    public RetryPolicy? RetryPolicy { get; set; }

    [JsonProperty("notificationScope")]
    public string? NotificationScope { get; set; }

    [JsonProperty("securityPolicy")]
    public SecurityPolicy? SecurityPolicy { get; set; }
}
