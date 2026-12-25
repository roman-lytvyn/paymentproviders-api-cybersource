using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Cybersource.Models;

namespace PaymentProviders.Api.Cybersource.Webhooks;

/// <summary>
/// Reads a webhook body and puts its <c>payloads</c> into the property that matches the event type
/// (<c>payments.payments.accept</c> fills <see cref="CybersourceWebhookEvent.Payment"/>). Payloads of another event type, or
/// payloads that do not fit the model, are kept in <see cref="CybersourceWebhookEvent.Other"/>.
/// </summary>
internal sealed class CybersourceWebhookEventConverter : JsonConverter<CybersourceWebhookEvent>
{
	public override bool CanWrite => false;

	public override CybersourceWebhookEvent? ReadJson(JsonReader reader, Type objectType, CybersourceWebhookEvent? existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		if (reader.TokenType == JsonToken.Null)
			return null;

		var body = JObject.Load(reader);
		var result = new CybersourceWebhookEvent
		{
			WebhookId = body.Value<string>("webhookId"),
			OrganizationId = body.Value<string>("organizationId"),
			TransactionTraceId = body.Value<string>("transactionTraceId"),
			RequestType = body.Value<string>("requestType"),
			RetryNumber = body.Value<string>("retryNumber"),
			ProductId = body.Value<string>("productId"),
			EventType = body.Value<string>("eventType"),
			EventDate = body.Value<string>("eventDate")
		};

		var payloads = body["payloads"];
		if (payloads != null && payloads.Type != JTokenType.Null && !ReadPayloads(result, payloads))
			result.Other = payloads.ToString(Formatting.None);
		return result;
	}

	private static bool ReadPayloads(CybersourceWebhookEvent result, JToken payloads)
	{
		if (payloads is not JObject data)
			return false;

		try
		{
			if (data["testPayload"] != null)
			{
				result.Test = data["testPayload"]!.ToObject<TestPayload>();
				return true;
			}

			var type = result.EventType ?? "";
			if (type.StartsWith("payments.", StringComparison.Ordinal) || type.StartsWith("uc.orders.", StringComparison.Ordinal))
			{
				result.Payment = data.ToObject<CreatePaymentResponse>();
				return true;
			}
			return false;
		}
		catch (JsonException)
		{
			return false;
		}
	}

	public override void WriteJson(JsonWriter writer, CybersourceWebhookEvent? value, JsonSerializer serializer) =>
		throw new NotSupportedException();
}
