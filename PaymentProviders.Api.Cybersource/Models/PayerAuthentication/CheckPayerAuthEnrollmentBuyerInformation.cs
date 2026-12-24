using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CheckPayerAuthEnrollmentBuyerInformation
{
    [JsonProperty("merchantCustomerId")]
    public string? MerchantCustomerId { get; set; }

    [JsonProperty("personalIdentification")]
    public List<PersonalIdentification>? PersonalIdentification { get; set; }

    [JsonProperty("mobilePhone")]
    public long? MobilePhone { get; set; }

    [JsonProperty("workPhone")]
    public long? WorkPhone { get; set; }
}
