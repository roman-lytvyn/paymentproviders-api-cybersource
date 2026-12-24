namespace PaymentProviders.Api.Cybersource.Models;

/// <summary>Card type codes of the card information of a payment or a stored card.</summary>
public static class CardType
{
	/// <summary>Visa.</summary>
	public const string Visa = "001";

	/// <summary>Mastercard.</summary>
	public const string Mastercard = "002";

	/// <summary>American Express.</summary>
	public const string AmericanExpress = "003";

	/// <summary>Discover.</summary>
	public const string Discover = "004";

	/// <summary>Diners Club.</summary>
	public const string DinersClub = "005";

	/// <summary>JCB.</summary>
	public const string Jcb = "007";

	/// <summary>Maestro international.</summary>
	public const string Maestro = "042";

	/// <summary>Cartes Bancaires.</summary>
	public const string CartesBancaires = "036";

	/// <summary>China UnionPay.</summary>
	public const string UnionPay = "062";
}
