using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetAccountInfoResponse
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("paymentAccountInformation")]
    public BinLookupPaymentAccountInformation? PaymentAccountInformation { get; set; }

    [JsonProperty("issuerInformation")]
    public BinLookupIssuerInformation? IssuerInformation { get; set; }

    [JsonProperty("payoutInformation")]
    public PayoutInformation? PayoutInformation { get; set; }
}
