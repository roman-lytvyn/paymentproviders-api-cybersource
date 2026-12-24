using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateQueryApiResultErrorInformation
{
    [JsonProperty("details")]
    public List<CreateQueryApiResultErrorInformationDetails>? Details { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
