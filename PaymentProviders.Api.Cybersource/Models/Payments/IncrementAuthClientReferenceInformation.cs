using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class IncrementAuthClientReferenceInformation
{
    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("partner")]
    public ClientReferenceInformationPartner? Partner { get; set; }

    [JsonProperty("applicationName")]
    public string? ApplicationName { get; set; }

    [JsonProperty("applicationVersion")]
    public string? ApplicationVersion { get; set; }

    [JsonProperty("applicationUser")]
    public string? ApplicationUser { get; set; }

    [JsonProperty("transactionId")]
    public string? TransactionId { get; set; }
}
