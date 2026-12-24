using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Responses
{
    [JsonProperty("resource")]
    public string? Resource { get; set; }

    [JsonProperty("httpStatus")]
    public long? HttpStatus { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("errors")]
    public List<Errors>? Errors { get; set; }
}
