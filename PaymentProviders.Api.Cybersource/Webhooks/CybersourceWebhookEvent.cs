using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.Cybersource.Webhooks;

/// <summary>The body of a webhook notification.</summary>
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

	/// <summary>Product the event belongs to, such as <c>payments</c>.</summary>
	public string? ProductId { get; set; }

	/// <summary>Type of the event, such as <c>payments.payments.accept</c>.</summary>
	public string? EventType { get; set; }

	/// <summary>When the event happened.</summary>
	public string? EventDate { get; set; }

	/// <summary>The <c>payloads</c> of the event as JSON text; its shape depends on <see cref="EventType"/>.</summary>
	public string? Payload { get; set; }

	/// <summary>Reads the payload as the given model.</summary>
	public T? ReadPayload<T>() where T : class =>
		Payload == null ? null : JsonConvert.DeserializeObject<T>(Payload);
}

internal sealed class CybersourceWebhookEventConverter : JsonConverter<CybersourceWebhookEvent>
{
	public override bool CanWrite => false;

	public override CybersourceWebhookEvent? ReadJson(JsonReader reader, Type objectType, CybersourceWebhookEvent? existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		if (reader.TokenType == JsonToken.Null)
			return null;

		var body = JObject.Load(reader);
		var payload = body["payloads"];
		return new CybersourceWebhookEvent
		{
			WebhookId = body.Value<string>("webhookId"),
			OrganizationId = body.Value<string>("organizationId"),
			TransactionTraceId = body.Value<string>("transactionTraceId"),
			RequestType = body.Value<string>("requestType"),
			RetryNumber = body.Value<string>("retryNumber"),
			ProductId = body.Value<string>("productId"),
			EventType = body.Value<string>("eventType"),
			EventDate = body.Value<string>("eventDate"),
			Payload = payload == null || payload.Type == JTokenType.Null ? null : payload.ToString(Formatting.None)
		};
	}

	public override void WriteJson(JsonWriter writer, CybersourceWebhookEvent? value, JsonSerializer serializer) =>
		throw new NotSupportedException();
}
