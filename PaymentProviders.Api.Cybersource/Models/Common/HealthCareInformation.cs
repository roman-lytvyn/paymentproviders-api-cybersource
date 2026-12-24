using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class HealthCareInformation
{
    [JsonProperty("amountDetails")]
    public List<HealthCareInformationAmountDetails>? AmountDetails { get; set; }
}
