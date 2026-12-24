using PaymentProviders.Api.Core;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource;

/// <summary>
/// Entry point of the Cybersource REST API. Each resource is a property with its operations; every call returns a
/// <see cref="CybersourceResponse{T}"/> and never throws for API errors. Create it once and share it.
/// </summary>
public sealed partial class CybersourceApiClient
{
	/// <summary>Creates the client.</summary>
	/// <param name="settings">Credentials, environment and client options.</param>
	/// <param name="logger">Receives every request and response, including the signature.</param>
	/// <param name="innerHandler">Handler that performs the requests; a new <see cref="HttpClientHandler"/> when omitted.</param>
	public CybersourceApiClient(CybersourceApiSettings settings, IApiLogger? logger = null, HttpMessageHandler? innerHandler = null)
	{
		if (settings == null)
			throw new ArgumentNullException(nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.OrganizationId))
			throw new ArgumentException("OrganizationId is required.", nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.KeyId))
			throw new ArgumentException("KeyId is required.", nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.SharedSecret))
			throw new ArgumentException("SharedSecret is required.", nameof(settings));

		var transportHandler = innerHandler ?? new HttpClientHandler();
		var logging = logger != null ? new HttpLoggingHandler(logger, transportHandler) : transportHandler;
		var handler = new CybersourceSignatureHandler(settings, logging);

		var httpClient = new HttpClient(handler, disposeHandler: false)
		{
			BaseAddress = new Uri(settings.Environment == CybersourceEnvironment.Live ? "https://api.cybersource.com" : "https://apitest.cybersource.com")
		};
		httpClient.DefaultRequestHeaders.UserAgent.Add(new System.Net.Http.Headers.ProductInfoHeaderValue("PaymentProviders.Api.Cybersource", typeof(CybersourceApiClient).Assembly.GetName().Version?.ToString(3)));
		if (settings.Timeout != null)
			httpClient.Timeout = settings.Timeout.Value;

		CreateServices(new CybersourceTransport(settings, _ => httpClient));
	}

	/// <summary>Creates a client for the sandbox or the production system.</summary>
	public static CybersourceApiClient Create(string organizationId, string keyId, string sharedSecret, CybersourceEnvironment environment = CybersourceEnvironment.Sandbox) =>
		new(new CybersourceApiSettings { OrganizationId = organizationId, KeyId = keyId, SharedSecret = sharedSecret, Environment = environment });
}
