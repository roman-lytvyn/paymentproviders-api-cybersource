using System.Net;

namespace PaymentProviders.Api.Cybersource;

/// <summary>The outcome of one Cybersource call. API errors are returned here, not thrown.</summary>
public partial class CybersourceResponse
{
	public HttpStatusCode StatusCode { get; set; }

	/// <summary>The error Cybersource returned, when the call failed.</summary>
	public CybersourceError? Error { get; set; }

	/// <summary>Correlation identifier of the call (<c>v-c-correlation-id</c>); quote it when asking Cybersource about the call.</summary>
	public string? CorrelationId { get; set; }

	/// <summary>Identifier of the request (<c>x-requestid</c>).</summary>
	public string? RequestId { get; set; }

	/// <summary>Version of the resource (<c>ETag</c>), to send back as <see cref="CybersourceRequestOptions.IfMatch"/>.</summary>
	public string? ETag { get; set; }

	public bool IsSuccess => Error == null && (int)StatusCode >= 200 && (int)StatusCode < 300;
}
