namespace PaymentProviders.Api.Cybersource.IntegrationTests;

/// <summary>
/// Base of the integration tests, which call the Cybersource sandbox with the keys of a sandbox account. They are
/// skipped (not failed) when no key is configured, see <see cref="CybersourceTestConfig"/>.
/// </summary>
public abstract class TestsBase
{
	private static CybersourceApiClient? _client;

	/// <summary>A client whose requests are counted in the endpoint report.</summary>
	protected static CybersourceApiClient Api
	{
		get
		{
			if (!CybersourceTestConfig.IsComplete)
				Assert.Ignore("Set CYBERSOURCE_ORGANIZATION_ID, CYBERSOURCE_KEY_ID and CYBERSOURCE_SHARED_SECRET (or CYBERSOURCE_KEY_FILE) to the keys of a Cybersource sandbox account to run the integration tests.");

			return _client ??= new CybersourceApiClient(new CybersourceApiSettings
			{
				OrganizationId = CybersourceTestConfig.OrganizationId!,
				KeyId = CybersourceTestConfig.KeyId!,
				SharedSecret = CybersourceTestConfig.SharedSecret!,
				Environment = CybersourceEnvironment.Sandbox,
				Timeout = TimeSpan.FromSeconds(60)
			}, innerHandler: new EndpointRecorder());
		}
	}

	/// <summary>Fails the test unless Cybersource accepted the call, and returns what it answered with.</summary>
	protected static T Ok<T>(CybersourceResponse<T> response)
	{
		Assert.That(response.IsSuccess, Is.True, Describe(response));
		Assert.That(response.Value, Is.Not.Null);
		return response.Value!;
	}

	/// <summary>Fails the test unless Cybersource accepted a call that answers without a body.</summary>
	protected static void Ok(CybersourceResponse response) =>
		Assert.That(response.IsSuccess, Is.True, Describe(response));

	/// <summary>Fails the test unless Cybersource refused the call with an error of the 4xx kind.</summary>
	protected static void Refused(CybersourceResponse response)
	{
		Assert.That((int)response.StatusCode, Is.InRange(400, 499), Describe(response));
		Assert.That(response.Error, Is.Not.Null);
	}

	/// <summary>The status and error of a response, for assertion messages.</summary>
	protected static string Describe(CybersourceResponse response) =>
		$"{(int)response.StatusCode}: {response.Error}";

	/// <summary>A reference that no earlier run has used.</summary>
	protected static string Unique(string prefix) => $"{prefix}-{DateTime.UtcNow:yyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6]}";
}
