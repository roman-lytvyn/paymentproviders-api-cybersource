using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Webhooks;

/// <summary>
/// Checks that a webhook notification comes from Cybersource: the <c>v-c-signature</c> header holds <c>keyId</c>,
/// <c>algorithm</c> and <c>signature</c>, the base64 HMAC-SHA256 of the raw body keyed with the shared key saved for the webhook.
/// </summary>
public class CybersourceWebhookVerifier
{
	private readonly byte[] _key;

	/// <param name="sharedKey">The base64 key that was saved for the webhook subscription.</param>
	public CybersourceWebhookVerifier(string sharedKey)
	{
		if (string.IsNullOrWhiteSpace(sharedKey))
			throw new ArgumentException("Shared key is required.", nameof(sharedKey));

		_key = Convert.FromBase64String(sharedKey);
	}

	/// <param name="signature">Value of the <c>v-c-signature</c> header.</param>
	/// <param name="body">The request body exactly as received.</param>
	public bool Verify(string? signature, string? body)
	{
		if (string.IsNullOrEmpty(signature) || body == null)
			return false;

		var provided = Field(signature!, "signature");
		if (provided == null)
			return false;
		var algorithm = Field(signature!, "algorithm");
		if (algorithm != null && !string.Equals(algorithm, "HmacSHA256", StringComparison.OrdinalIgnoreCase))
			return false;

		using var hmac = new HMACSHA256(_key);
		var expected = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(body)));
		return FixedTimeEquals(provided, expected);
	}

	/// <summary>Reads the notification of a verified webhook.</summary>
	public static CybersourceWebhookEvent Parse(string body) =>
		JsonConvert.DeserializeObject<CybersourceWebhookEvent>(body)
		?? throw new ArgumentException("The body holds no notification.", nameof(body));

	private static string? Field(string header, string name)
	{
		foreach (var part in header.Split(','))
		{
			var pair = part.Split(new[] { '=' }, 2);
			if (pair.Length == 2 && pair[0].Trim() == name)
				return pair[1].Trim().Trim('"');
		}
		return null;
	}

	private static bool FixedTimeEquals(string left, string right)
	{
		if (left.Length != right.Length)
			return false;

		var difference = 0;
		for (var i = 0; i < left.Length; i++)
			difference |= left[i] ^ right[i];
		return difference == 0;
	}
}
