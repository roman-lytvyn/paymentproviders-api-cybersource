using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PostTokenPaymentCredentialsV3Request
{
    [JsonProperty("paymentCredentialType")]
    public string? PaymentCredentialType { get; set; }

    [JsonProperty("transactionType")]
    public string? TransactionType { get; set; }

    [JsonProperty("clientCorrelationId")]
    public string? ClientCorrelationId { get; set; }

    [JsonProperty("orderInformation")]
    public PostTokenPaymentCredentialsV3OrderInformation? OrderInformation { get; set; }

    [JsonProperty("merchantInformation")]
    public PostTokenPaymentCredentialsV3MerchantInformation? MerchantInformation { get; set; }

    [JsonProperty("deviceInformation")]
    public PostTokenPaymentCredentialsV3DeviceInformation? DeviceInformation { get; set; }

    [JsonProperty("authenticatedIdentities")]
    public List<PostTokenPaymentCredentialsV3AuthenticatedIdentities>? AuthenticatedIdentities { get; set; }
}
