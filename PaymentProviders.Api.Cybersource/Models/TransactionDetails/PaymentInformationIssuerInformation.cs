using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentInformationIssuerInformation
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("binLength")]
    public string? BinLength { get; set; }

    [JsonProperty("phoneNumber")]
    public string? PhoneNumber { get; set; }

    [JsonProperty("transactionInformation")]
    public string? TransactionInformation { get; set; }
}
