namespace PaymentProviders.Api.Cybersource.Models;

/// <summary>Status of a payment, capture, refund, void or credit.</summary>
public static class PaymentStatus
{
	/// <summary>The authorization succeeded.</summary>
	public const string Authorized = "AUTHORIZED";

	/// <summary>The request was accepted and is processed later, as captures and refunds are.</summary>
	public const string Pending = "PENDING";

	/// <summary>The issuer or Cybersource declined the request.</summary>
	public const string Declined = "DECLINED";

	/// <summary>The request was malformed or incomplete.</summary>
	public const string InvalidRequest = "INVALID_REQUEST";

	/// <summary>The authorization succeeded and fraud review is pending.</summary>
	public const string AuthorizedPendingReview = "AUTHORIZED_PENDING_REVIEW";

	/// <summary>The authorization succeeded and was then declined by risk rules.</summary>
	public const string AuthorizedRiskDeclined = "AUTHORIZED_RISK_DECLINED";

	/// <summary>Only part of the amount was authorized.</summary>
	public const string PartialAuthorized = "PARTIAL_AUTHORIZED";

	/// <summary>The authorization was reversed.</summary>
	public const string Reversed = "REVERSED";

	/// <summary>The transaction was voided.</summary>
	public const string Voided = "VOIDED";

	/// <summary>The transaction was sent to the processor for settlement.</summary>
	public const string Transmitted = "TRANSMITTED";
}
