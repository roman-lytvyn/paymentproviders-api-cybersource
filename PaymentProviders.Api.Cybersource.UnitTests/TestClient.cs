namespace PaymentProviders.Api.Cybersource.UnitTests;

public static class TestClient
{
	/// <summary>A Base64 value the tests use as the shared secret.</summary>
	public const string Secret = "c2VjcmV0LWZvci10ZXN0cy0wMTIzNDU2Nzg5YWJjZGVm";

	public static CybersourceApiClient Client(this StubHandler stub) =>
		new(new CybersourceApiSettings { OrganizationId = "org-1", KeyId = "key-1", SharedSecret = Secret }, innerHandler: stub);

	public static void AssertSignedIn(HttpRequestMessage request)
	{
		Assert.That(request.Headers.GetValues("v-c-merchant-id").Single(), Is.EqualTo("org-1"));
		Assert.That(request.Headers.GetValues("Signature").Single(), Does.StartWith("keyid=\"key-1\", algorithm=\"HmacSHA256\""));
		Assert.That(request.RequestUri!.Host, Is.EqualTo("apitest.cybersource.com"));
	}
}
