namespace PaymentProviders.Api.Cybersource;

/// <summary>Which Cybersource system the calls go to. Each one has keys of its own.</summary>
public enum CybersourceEnvironment
{
	/// <summary>The test system, <c>apitest.cybersource.com</c>.</summary>
	Sandbox,

	/// <summary>The production system, <c>api.cybersource.com</c>.</summary>
	Live
}
