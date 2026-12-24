using System.Text.Json;

namespace PaymentProviders.Api.Cybersource.IntegrationTests;

/// <summary>
/// Settings of the Cybersource sandbox account the integration tests run against. Each value comes from an environment
/// variable, with a JSON key file as the fallback. The file is named by <c>CYBERSOURCE_KEY_FILE</c> and holds the members
/// named in brackets:
/// <list type="bullet">
/// <item><c>CYBERSOURCE_ORGANIZATION_ID</c> [<c>organizationId</c>] - the organization (merchant) ID of the sandbox account.</item>
/// <item><c>CYBERSOURCE_KEY_ID</c> [<c>keyId</c>] - the identifier of the shared secret key.</item>
/// <item><c>CYBERSOURCE_SHARED_SECRET</c> [<c>sharedSecret</c>] - the shared secret key.</item>
/// </list>
/// </summary>
public static class CybersourceTestConfig
{
	public static string? OrganizationId => Read("CYBERSOURCE_ORGANIZATION_ID", "organizationId");

	public static string? KeyId => Read("CYBERSOURCE_KEY_ID", "keyId");

	public static string? SharedSecret => Read("CYBERSOURCE_SHARED_SECRET", "sharedSecret");

	public static bool IsComplete => OrganizationId != null && KeyId != null && SharedSecret != null;

	private static string? Read(string variable, string member)
	{
		var value = Environment.GetEnvironmentVariable(variable);
		if (string.IsNullOrWhiteSpace(value))
			value = FromFile(member);
		return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
	}

	private static string? FromFile(string member)
	{
		var path = Environment.GetEnvironmentVariable("CYBERSOURCE_KEY_FILE");
		if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
			return null;

		var text = File.ReadAllText(path);
		if (string.IsNullOrWhiteSpace(text))
			return null;

		using var document = JsonDocument.Parse(text);
		if (document.RootElement.ValueKind != JsonValueKind.Object)
			return null;
		foreach (var property in document.RootElement.EnumerateObject())
			if (string.Equals(property.Name, member, StringComparison.OrdinalIgnoreCase) && property.Value.ValueKind == JsonValueKind.String)
				return property.Value.GetString();
		return null;
	}
}
