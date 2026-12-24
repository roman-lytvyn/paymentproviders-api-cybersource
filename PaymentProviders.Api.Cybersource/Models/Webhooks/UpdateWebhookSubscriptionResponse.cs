using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class UpdateWebhookSubscriptionResponse
{
    [JsonProperty("webhookId")]
    public string? WebhookId { get; set; }

    [JsonProperty("organizationId")]
    public string? OrganizationId { get; set; }

    [JsonProperty("products")]
    public List<Products>? Products { get; set; }

    [JsonProperty("webhookUrl")]
    public string? WebhookUrl { get; set; }

    [JsonProperty("healthCheckUrl")]
    public string? HealthCheckUrl { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("retryPolicy")]
    public RetryPolicy? RetryPolicy { get; set; }

    [JsonProperty("securityPolicy")]
    public SecurityPolicy? SecurityPolicy { get; set; }

    [JsonProperty("createdOn")]
    public string? CreatedOn { get; set; }

    [JsonProperty("updatedOn")]
    public string? UpdatedOn { get; set; }

    [JsonProperty("notificationScope")]
    public string? NotificationScope { get; set; }
}
