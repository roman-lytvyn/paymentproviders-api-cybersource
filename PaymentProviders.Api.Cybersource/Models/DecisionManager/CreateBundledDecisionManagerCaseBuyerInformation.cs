using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCaseBuyerInformation
{
    [JsonProperty("merchantCustomerId")]
    public string? MerchantCustomerId { get; set; }

    [JsonProperty("username")]
    public string? Username { get; set; }

    [JsonProperty("hashedPassword")]
    public string? HashedPassword { get; set; }

    [JsonProperty("dateOfBirth")]
    public string? DateOfBirth { get; set; }

    [JsonProperty("personalIdentification")]
    public List<PersonalIdentification>? PersonalIdentification { get; set; }

    [JsonProperty("loyalty")]
    public BuyerInformationLoyalty? Loyalty { get; set; }
}
