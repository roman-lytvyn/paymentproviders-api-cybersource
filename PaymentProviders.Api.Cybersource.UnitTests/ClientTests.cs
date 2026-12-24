using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using PaymentProviders.Api.Cybersource.Models;

namespace PaymentProviders.Api.Cybersource.UnitTests;

public class ClientTests
{
	[TestCase(CybersourceEnvironment.Sandbox, "apitest.cybersource.com")]
	[TestCase(CybersourceEnvironment.Live, "api.cybersource.com")]
	public async Task Environment_chooses_the_address(CybersourceEnvironment environment, string host)
	{
		var stub = new StubHandler();
		var client = new CybersourceApiClient(new CybersourceApiSettings { OrganizationId = "o", KeyId = "k", SharedSecret = TestClient.Secret, Environment = environment }, innerHandler: stub);

		await client.Payments.CreatePaymentAsync(new CreatePaymentRequest());

		Assert.That(stub.Requests.Single().RequestUri!.Host, Is.EqualTo(host));
	}

	[Test]
	public async Task Signature_covers_host_date_target_digest_and_merchant()
	{
		var stub = new StubHandler();

		await stub.Client().Payments.CreatePaymentAsync(new CreatePaymentRequest());

		var request = stub.Requests.Single();
		var date = request.Headers.GetValues("Date").Single();
		var digest = request.Headers.GetValues("Digest").Single();
		Assert.That(digest, Is.EqualTo("SHA-256=" + Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(stub.Bodies.Single())))));

		var text = $"host: apitest.cybersource.com\ndate: {date}\n(request-target): post /pts/v2/payments\ndigest: {digest}\nv-c-merchant-id: org-1";
		using var hmac = new HMACSHA256(Convert.FromBase64String(TestClient.Secret));
		var expected = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(text)));
		var header = request.Headers.GetValues("Signature").Single();
		Assert.That(Regex.Match(header, "signature=\"([^\"]+)\"").Groups[1].Value, Is.EqualTo(expected));
		Assert.That(header, Does.Contain("headers=\"host date (request-target) digest v-c-merchant-id\""));
	}

	[Test]
	public async Task Post_without_body_sends_an_empty_json_object()
	{
		var stub = new StubHandler();

		await stub.Client().Subscriptions.SuspendSubscriptionAsync("123");

		Assert.That(stub.Bodies.Single(), Is.EqualTo("{}"));
		Assert.That(stub.Requests.Single().Headers.Contains("Digest"), Is.True);
	}

	[Test]
	public async Task Read_request_has_no_digest_and_signs_the_query_path()
	{
		var stub = new StubHandler();

		await stub.Client().TransactionDetails.GetTransactionAsync("123");

		var request = stub.Requests.Single();
		Assert.That(request.Headers.Contains("Digest"), Is.False);
		var date = request.Headers.GetValues("Date").Single();
		var text = $"host: apitest.cybersource.com\ndate: {date}\n(request-target): get /tss/v2/transactions/123\nv-c-merchant-id: org-1";
		using var hmac = new HMACSHA256(Convert.FromBase64String(TestClient.Secret));
		var expected = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(text)));
		var header = request.Headers.GetValues("Signature").Single();
		Assert.That(Regex.Match(header, "signature=\"([^\"]+)\"").Groups[1].Value, Is.EqualTo(expected));
	}

	[TestCase("{\"response\":{\"rmsg\":\"Bad Request\"}}", "Bad Request")]
	[TestCase("{\"statusCode\":400,\"errorCode\":\"Validation Error\",\"errorDescription\":\"name is invalid\"}", "name is invalid")]
	[TestCase("{\"errors\":[{\"type\":\"invalidRequest\",\"message\":\"Bad type\"}]}", "Bad type")]
	public async Task Other_error_shapes_are_parsed(string body, string message)
	{
		var stub = new StubHandler(_ => StubHandler.Json(System.Net.HttpStatusCode.BadRequest, body));

		var result = await stub.Client().Payments.CreatePaymentAsync(new CreatePaymentRequest());

		Assert.That(result.Error!.Message, Is.EqualTo(message));
	}

	[Test]
	public void Credentials_are_required()
	{
		Assert.Throws<ArgumentException>(() => CybersourceApiClient.Create("", "k", TestClient.Secret));
		Assert.Throws<ArgumentException>(() => CybersourceApiClient.Create("o", "", TestClient.Secret));
		Assert.Throws<ArgumentException>(() => CybersourceApiClient.Create("o", "k", ""));
	}

	[Test]
	public async Task Error_body_is_parsed()
	{
		var stub = new StubHandler(_ => StubHandler.Json(System.Net.HttpStatusCode.BadRequest, "{\"status\":\"INVALID_REQUEST\",\"reason\":\"MISSING_FIELD\",\"message\":\"Declined\",\"details\":[{\"field\":\"orderInformation.amountDetails.currency\",\"reason\":\"MISSING_FIELD\"}]}"));

		var result = await stub.Client().Payments.CreatePaymentAsync(new CreatePaymentRequest());

		Assert.That(result.IsSuccess, Is.False);
		Assert.That(result.Error!.Reason, Is.EqualTo("MISSING_FIELD"));
		Assert.That(result.Error.Details!.Single().Field, Is.EqualTo("orderInformation.amountDetails.currency"));
	}
}
