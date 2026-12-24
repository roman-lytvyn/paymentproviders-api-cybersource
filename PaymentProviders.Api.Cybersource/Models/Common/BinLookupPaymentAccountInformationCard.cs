using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BinLookupPaymentAccountInformationCard
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("brandName")]
    public string? BrandName { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("maxLength")]
    public string? MaxLength { get; set; }

    [JsonProperty("credentialType")]
    public string? CredentialType { get; set; }

    [JsonProperty("brands")]
    public List<Brands>? Brands { get; set; }
}
