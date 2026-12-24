using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace PaymentProviders.Api.Cybersource;

/// <summary>Signs every request with the HTTP Signature scheme Cybersource uses (HMAC SHA-256 over the host, date, target, digest and merchant ID).</summary>
internal sealed class CybersourceSignatureHandler : DelegatingHandler
{
	private readonly CybersourceApiSettings _settings;

	public CybersourceSignatureHandler(CybersourceApiSettings settings, HttpMessageHandler inner) : base(inner) => _settings = settings;

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		var method = request.Method.Method.ToLowerInvariant();
		var hasBody = method is "post" or "put" or "patch";
		var host = request.RequestUri!.Authority;
		var date = DateTime.UtcNow.ToString("r", CultureInfo.InvariantCulture);
		var merchant = request.Headers.TryGetValues("v-c-merchant-id", out var values) ? values.First() : _settings.OrganizationId;
		var target = $"{method} {request.RequestUri.PathAndQuery}";

		var names = new List<string> { "host", "date", "(request-target)" };
		var lines = new List<string> { $"host: {host}", $"date: {date}", $"(request-target): {target}" };

		if (hasBody)
		{
			// Cybersource refuses a POST, PUT or PATCH that carries no body, so an empty JSON object stands in for it.
			request.Content ??= new StringContent("{}", Encoding.UTF8, "application/json");
			var bytes = request.Content == null ? Array.Empty<byte>() : await request.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
			using var sha = SHA256.Create();
			var digest = "SHA-256=" + Convert.ToBase64String(sha.ComputeHash(bytes));
			request.Headers.Remove("Digest");
			request.Headers.TryAddWithoutValidation("Digest", digest);
			names.Add("digest");
			lines.Add($"digest: {digest}");
		}

		names.Add("v-c-merchant-id");
		lines.Add($"v-c-merchant-id: {merchant}");

		byte[] key = Convert.FromBase64String(_settings.SharedSecret);
		using var hmac = new HMACSHA256(key);
		var signature = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(string.Join("\n", lines))));

		request.Headers.Remove("v-c-merchant-id");
		request.Headers.TryAddWithoutValidation("v-c-merchant-id", merchant);
		request.Headers.Remove("Date");
		request.Headers.TryAddWithoutValidation("Date", date);
		request.Headers.Remove("Signature");
		request.Headers.TryAddWithoutValidation("Signature",
			$"keyid=\"{_settings.KeyId}\", algorithm=\"HmacSHA256\", headers=\"{string.Join(" ", names)}\", signature=\"{signature}\"");

		return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
	}
}
