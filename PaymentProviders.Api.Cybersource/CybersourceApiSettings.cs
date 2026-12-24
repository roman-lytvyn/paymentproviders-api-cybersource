namespace PaymentProviders.Api.Cybersource;

/// <summary>Connection settings of a <see cref="CybersourceApiClient"/>.</summary>
public class CybersourceApiSettings
{
	/// <summary>Organization ID (merchant ID) of the account, sent as <c>v-c-merchant-id</c>.</summary>
	public string OrganizationId { get; set; } = null!;

	/// <summary>Identifier of the shared secret key (the <c>Key</c> column of the Business Center key list).</summary>
	public string KeyId { get; set; } = null!;

	/// <summary>The shared secret key, as shown once when the key is generated (Base64).</summary>
	public string SharedSecret { get; set; } = null!;

	public CybersourceEnvironment Environment { get; set; } = CybersourceEnvironment.Sandbox;

	/// <summary>How long to wait for an answer. When not set, the <see cref="System.Net.Http.HttpClient"/> default of 100 seconds applies.</summary>
	public TimeSpan? Timeout { get; set; }
}
