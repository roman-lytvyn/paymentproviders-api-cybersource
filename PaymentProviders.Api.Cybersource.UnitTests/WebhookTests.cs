using System.Security.Cryptography;
using System.Text;
using PaymentProviders.Api.Cybersource.Webhooks;

namespace PaymentProviders.Api.Cybersource.UnitTests;

public class WebhookTests
{
	private const string Body = "{\"webhookId\":\"wh-1\",\"productId\":\"payments\",\"eventType\":\"payments.payments.accept\",\"eventDate\":\"2026-01-02T03:04:05Z\",\"payloads\":{\"id\":\"pay-1\",\"status\":\"AUTHORIZED\"},\"organizationId\":\"org-1\",\"transactionTraceId\":\"trace-1\",\"requestType\":\"NEW\",\"retryNumber\":\"0\"}";
	private static readonly string Key = Convert.ToBase64String(Encoding.UTF8.GetBytes("0123456789abcdef0123456789abcdef"));

	private static string Header(string body, string algorithm = "HmacSHA256")
	{
		using var hmac = new HMACSHA256(Convert.FromBase64String(Key));
		var signature = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(body)));
		return $"keyId=\"k-1\", algorithm=\"{algorithm}\", signature=\"{signature}\"";
	}

	[Test]
	public void Accepts_a_signed_body() =>
		Assert.That(new CybersourceWebhookVerifier(Key).Verify(Header(Body), Body), Is.True);

	[Test]
	public void Rejects_a_changed_body() =>
		Assert.That(new CybersourceWebhookVerifier(Key).Verify(Header(Body), Body + " "), Is.False);

	[TestCase(null)]
	[TestCase("")]
	[TestCase("keyId=\"k-1\"")]
	public void Rejects_a_missing_signature(string? header) =>
		Assert.That(new CybersourceWebhookVerifier(Key).Verify(header, Body), Is.False);

	[Test]
	public void Rejects_another_algorithm() =>
		Assert.That(new CybersourceWebhookVerifier(Key).Verify(Header(Body, "HmacSHA512"), Body), Is.False);

	[Test]
	public void Reads_the_event_and_its_payload()
	{
		var notification = CybersourceWebhookVerifier.Parse(Body);

		Assert.That(notification.WebhookId, Is.EqualTo("wh-1"));
		Assert.That(notification.OrganizationId, Is.EqualTo("org-1"));
		Assert.That(notification.TransactionTraceId, Is.EqualTo("trace-1"));
		Assert.That(notification.RetryNumber, Is.EqualTo("0"));
		Assert.That(notification.ProductId, Is.EqualTo("payments"));
		Assert.That(notification.EventType, Is.EqualTo("payments.payments.accept"));
		Assert.That(notification.Payment!.Status, Is.EqualTo("AUTHORIZED"));
		Assert.That(notification.Other, Is.Null);
	}

	[Test]
	public void Reads_the_test_notification()
	{
		var notification = CybersourceWebhookVerifier.Parse("{\"eventType\":\"tms.networktoken.provisioned\",\"payloads\":{\"testPayload\":{\"message\":\"Yay\"}}}");

		Assert.That(notification.Test!.Message, Is.EqualTo("Yay"));
		Assert.That(notification.Payment, Is.Null);
	}

	[Test]
	public void Keeps_payloads_of_other_events_as_text()
	{
		var notification = CybersourceWebhookVerifier.Parse("{\"eventType\":\"rbs.subscriptions.charge.created\",\"payloads\":{\"id\":\"s-1\"}}");

		Assert.That(notification.Other, Is.EqualTo("{\"id\":\"s-1\"}"));
		Assert.That(notification.Payment, Is.Null);
	}
}
