using Newtonsoft.Json;
using PaymentProviders.Api.Cybersource.Models;

namespace PaymentProviders.Api.Cybersource.Webhooks;

/// <summary>
/// The body of a webhook notification: the event that happened and its <c>payloads</c>, read as the model that matches the
/// event type.
/// </summary>
[JsonConverter(typeof(CybersourceWebhookEventConverter))]
public class CybersourceWebhookEvent
{
	/// <summary>Identifier of the webhook subscription that delivered the notification.</summary>
	public string? WebhookId { get; set; }

	/// <summary>Identifier of the merchant organization the event belongs to.</summary>
	public string? OrganizationId { get; set; }

	/// <summary>Identifier that traces the notification, unique per event.</summary>
	public string? TransactionTraceId { get; set; }

	/// <summary>Whether the delivery is a new event (<c>NEW</c>) or a retry.</summary>
	public string? RequestType { get; set; }

	/// <summary>How many times the delivery was retried; <c>0</c> for the first attempt.</summary>
	public string? RetryNumber { get; set; }

	/// <summary>Product the event belongs to, such as <c>tokenManagement</c>.</summary>
	public string? ProductId { get; set; }

	/// <summary>Type of the event, such as <c>tms.networktoken.provisioned</c>.</summary>
	public string? EventType { get; set; }

	/// <summary>When the event happened.</summary>
	public string? EventDate { get; set; }

	/// <summary>Set for the test notification of <c>WebhookSetup</c>.</summary>
	public TestPayload? Test { get; internal set; }

	/// <summary>Set for <c>payments.*</c> and <c>uc.orders.*</c> events.</summary>
	public CreatePaymentResponse? Payment { get; internal set; }

	/// <summary>Set when the event is of another type, or its payloads do not fit the typed model: the payloads as JSON text.</summary>
	public string? Other { get; internal set; }
}
