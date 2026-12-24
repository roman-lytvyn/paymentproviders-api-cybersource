using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class InfoCodes
{
    [JsonProperty("velocity")]
    public List<string>? Velocity { get; set; }

    [JsonProperty("address")]
    public List<string>? Address { get; set; }

    [JsonProperty("customerList")]
    public List<string>? CustomerList { get; set; }

    [JsonProperty("deviceBehavior")]
    public List<string>? DeviceBehavior { get; set; }

    [JsonProperty("identityChange")]
    public List<string>? IdentityChange { get; set; }

    [JsonProperty("internet")]
    public List<string>? Internet { get; set; }

    [JsonProperty("phone")]
    public List<string>? Phone { get; set; }

    [JsonProperty("suspicious")]
    public List<string>? Suspicious { get; set; }

    [JsonProperty("globalVelocity")]
    public List<string>? GlobalVelocity { get; set; }
}
