using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSessionRequestBuyerInformation
{
    [JsonProperty("dateOfBirth")]
    public string? DateOfBirth { get; set; }

    [JsonProperty("gender")]
    public string? Gender { get; set; }

    [JsonProperty("language")]
    public string? Language { get; set; }

    [JsonProperty("noteToSeller")]
    public string? NoteToSeller { get; set; }

    [JsonProperty("personalIdentification")]
    public List<BuyerInformationPersonalIdentification>? PersonalIdentification { get; set; }
}
