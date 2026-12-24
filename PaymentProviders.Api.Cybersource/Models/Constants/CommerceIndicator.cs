namespace PaymentProviders.Api.Cybersource.Models;

/// <summary>How a payment was taken, in the processing information of a payment.</summary>
public static class CommerceIndicator
{
	/// <summary>An e-commerce payment.</summary>
	public const string Internet = "internet";

	/// <summary>A mail or telephone order.</summary>
	public const string Moto = "moto";

	/// <summary>A recurring payment.</summary>
	public const string Recurring = "recurring";

	/// <summary>A recurring e-commerce payment.</summary>
	public const string RecurringInternet = "recurring_internet";

	/// <summary>An installment payment.</summary>
	public const string Installment = "install";
}
