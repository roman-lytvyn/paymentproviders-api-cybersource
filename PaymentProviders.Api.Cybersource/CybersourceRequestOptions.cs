namespace PaymentProviders.Api.Cybersource;

/// <summary>Headers of a single call.</summary>
public class CybersourceRequestOptions
{
	/// <summary><c>profile-id</c>: the Cybersource profile the call runs under, required by the Payments and Flex style services of some accounts.</summary>
	public string? ProfileId { get; set; }

	/// <summary><c>v-c-correlation-id</c>: your own identifier of the call, returned in the answer.</summary>
	public string? CorrelationId { get; set; }

	/// <summary><c>x-requestid</c>: identifier of the request.</summary>
	public string? RequestId { get; set; }

	/// <summary><c>if-match</c>: the version (ETag) the change is based on.</summary>
	public string? IfMatch { get; set; }

	/// <summary><c>v-c-merchant-id</c>: the merchant the call is made for, when it differs from the organization of the keys (portfolio accounts).</summary>
	public string? MerchantId { get; set; }

	/// <summary><c>v-c-organization-id</c>: the organization the call is made for.</summary>
	public string? OrganizationId { get; set; }

	/// <summary><c>v-c-sender-organization-id</c>: the organization that sends the call.</summary>
	public string? SenderOrganizationId { get; set; }

	/// <summary><c>v-c-permissions</c>: the permissions the call is made with.</summary>
	public string? Permissions { get; set; }
}
