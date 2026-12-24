using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class UpdateWebhookSubscriptionRequest
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("organizationId")]
    public string? OrganizationId { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("products")]
    public List<Products>? Products { get; set; }

    [JsonProperty("webhookUrl")]
    public string? WebhookUrl { get; set; }

    [JsonProperty("notificationScope")]
    public string? NotificationScope { get; set; }

    [JsonProperty("healthCheckUrl")]
    public string? HealthCheckUrl { get; set; }

    [JsonProperty("securityPolicy")]
    public SecurityPolicy? SecurityPolicy { get; set; }
}
