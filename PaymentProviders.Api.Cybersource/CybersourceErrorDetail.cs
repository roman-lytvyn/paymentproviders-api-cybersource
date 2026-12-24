using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource;

/// <summary>One field Cybersource refused.</summary>
public class CybersourceErrorDetail
{
	/// <summary>Path of the field.</summary>
	[JsonProperty("field")]
	public string? Field { get; set; }

	/// <summary>Why it was refused.</summary>
	[JsonProperty("reason")]
	public string? Reason { get; set; }
}
