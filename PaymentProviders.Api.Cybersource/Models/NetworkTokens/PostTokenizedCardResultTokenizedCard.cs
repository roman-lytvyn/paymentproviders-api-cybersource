using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PostTokenizedCardResultTokenizedCard
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("object")]
    public string? Object { get; set; }

    [JsonProperty("source")]
    public string? Source { get; set; }

    [JsonProperty("state")]
    public string? State { get; set; }

    [JsonProperty("enrollmentId")]
    public string? EnrollmentId { get; set; }

    [JsonProperty("tokenReferenceId")]
    public string? TokenReferenceId { get; set; }

    [JsonProperty("number")]
    public string? Number { get; set; }

    [JsonProperty("expirationMonth")]
    public string? ExpirationMonth { get; set; }

    [JsonProperty("expirationYear")]
    public string? ExpirationYear { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("reason")]
    public string? Reason { get; set; }

    [JsonProperty("cryptogram")]
    public string? Cryptogram { get; set; }

    [JsonProperty("securityCode")]
    public string? SecurityCode { get; set; }

    [JsonProperty("eci")]
    public string? Eci { get; set; }

    [JsonProperty("requestorId")]
    public string? RequestorId { get; set; }

    [JsonProperty("paymentAccountReference")]
    public string? PaymentAccountReference { get; set; }

    [JsonProperty("applicationTransactionCounter")]
    public string? ApplicationTransactionCounter { get; set; }

    [JsonProperty("card")]
    public TokenizedCardCard? Card { get; set; }

    [JsonProperty("verificationResults")]
    public VerificationResults? VerificationResults { get; set; }

    [JsonProperty("metadata")]
    public TokenizedCardMetadata? Metadata { get; set; }
}
