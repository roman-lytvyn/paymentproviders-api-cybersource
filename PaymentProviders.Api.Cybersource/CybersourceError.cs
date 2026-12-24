using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource;

/// <summary>The error Cybersource returned.</summary>
public class CybersourceError
{
	/// <summary>Status of the failed call, such as <c>INVALID_REQUEST</c>.</summary>
	[JsonProperty("status")]
	public string? Status { get; set; }

	/// <summary>Reason code, such as <c>MISSING_FIELD</c> or <c>AUTHENTICATION_FAILED</c>.</summary>
	[JsonProperty("reason")]
	public string? Reason { get; set; }

	/// <summary>What went wrong.</summary>
	[JsonProperty("message")]
	public string? Message { get; set; }

	/// <summary>The fields that were refused.</summary>
	[JsonProperty("details")]
	public List<CybersourceErrorDetail>? Details { get; set; }

	public override string ToString()
	{
		var details = Details == null ? null : string.Join(", ", Details.Select(detail => detail.Field));
		return string.Join(" ", new[] { Status, Reason, Message, details }.Where(text => !string.IsNullOrEmpty(text)));
	}
}
