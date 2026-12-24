namespace PaymentProviders.Api.Cybersource.Models;

/// <summary>How deliveries of a webhook subscription are secured.</summary>
public static class WebhookSecurityType
{
	/// <summary>Deliveries are signed with a shared key.</summary>
	public const string Key = "key";

	/// <summary>Deliveries carry an OAuth token.</summary>
	public const string OAuth = "oAuth";

	/// <summary>Deliveries carry a signed JWT.</summary>
	public const string OAuthJwt = "oAuth_JWT";
}
