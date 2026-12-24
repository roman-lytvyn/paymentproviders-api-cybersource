using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AddNegativeBuyerInformation
{
    [JsonProperty("personalIdentification")]
    public List<PersonalIdentification>? PersonalIdentification { get; set; }
}
