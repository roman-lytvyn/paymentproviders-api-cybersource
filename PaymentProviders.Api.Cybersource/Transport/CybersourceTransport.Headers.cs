using System.Net;
using System.Net.Http.Headers;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Transport;

internal sealed partial class CybersourceTransport
{
	public IDictionary<string, string> Headers(CybersourceRequestOptions? requestOptions)
	{
		var headers = new Dictionary<string, string>();
		Add(headers, "profile-id", requestOptions?.ProfileId);
		Add(headers, "v-c-correlation-id", requestOptions?.CorrelationId);
		Add(headers, "x-requestid", requestOptions?.RequestId);
		Add(headers, "if-match", requestOptions?.IfMatch);
		Add(headers, "v-c-merchant-id", requestOptions?.MerchantId);
		Add(headers, "v-c-organization-id", requestOptions?.OrganizationId);
		Add(headers, "v-c-sender-organization-id", requestOptions?.SenderOrganizationId);
		Add(headers, "v-c-permissions", requestOptions?.Permissions);
		return headers;
	}

	static partial void Annotate(CybersourceResponse response, HttpResponseHeaders headers)
	{
		response.CorrelationId = First(headers, "v-c-correlation-id");
		response.RequestId = First(headers, "x-requestid");
		response.ETag = headers.ETag?.ToString();
	}

	private static void Add(Dictionary<string, string> headers, string name, string? value)
	{
		if (value != null)
			headers[name] = value;
	}

	private static string? First(HttpResponseHeaders headers, string name) =>
		headers.TryGetValues(name, out var values) ? values.FirstOrDefault() : null;

	private static CybersourceError ParseError(string? body, HttpStatusCode status)
	{
		var json = ReadObject(body);
		if (json?["errors"] is Newtonsoft.Json.Linq.JArray { Count: > 0 } errors && errors[0] is Newtonsoft.Json.Linq.JObject first)
		{
			return new CybersourceError
			{
				Reason = first["type"]?.ToString(),
				Message = first["message"]?.ToString(),
				Details = (first["details"] as Newtonsoft.Json.Linq.JArray)?
					.Select(detail => new CybersourceErrorDetail { Field = detail["name"]?.ToString(), Reason = detail["location"]?.ToString() })
					.ToList()
			};
		}

		if (json?["errorDescription"] != null)
			return new CybersourceError { Reason = json["errorCode"]?.ToString(), Message = json["errorDescription"]?.ToString() };

		if (json?["response"]?["rmsg"] != null)
			return new CybersourceError { Message = json["response"]!["rmsg"]!.ToString() };

		var source = json?["errorInformation"] as Newtonsoft.Json.Linq.JObject ?? json;
		if (source?["reason"] != null || source?["message"] != null || source?["status"] != null)
		{
			try
			{
				var error = source.ToObject<CybersourceError>(JsonSerializer.Create(JsonSettings));
				if (error != null)
				{
					error.Status ??= json?["status"]?.ToString();
					return error;
				}
			}
			catch (JsonException)
			{
				// the body is kept as text below
			}
		}

		return Unreadable(string.IsNullOrWhiteSpace(body) ? status.ToString() : body!);
	}

	private static CybersourceError Unreadable(string message) => new() { Message = message };
}
