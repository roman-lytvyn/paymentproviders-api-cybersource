using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOrderRequestResultBuyerInformation
{
    [JsonProperty("personalIdentification")]
    public List<CreateOrderRequestResultBuyerInformationPersonalIdentification>? PersonalIdentification { get; set; }
}
