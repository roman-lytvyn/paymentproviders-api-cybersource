namespace PaymentProviders.Api.Cybersource;

/// <summary>The outcome of a Cybersource call that answers with a body.</summary>
public class CybersourceResponse<T> : CybersourceResponse
{
	/// <summary>The parsed body of a successful call; empty when Cybersource answered without one.</summary>
	public T? Value { get; set; }
}
