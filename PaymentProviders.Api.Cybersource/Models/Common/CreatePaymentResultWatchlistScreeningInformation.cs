using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePaymentResultWatchlistScreeningInformation
{
    [JsonProperty("ipCountryConfidence")]
    public long? IpCountryConfidence { get; set; }

    [JsonProperty("infoCodes")]
    public List<string>? InfoCodes { get; set; }

    [JsonProperty("watchList")]
    public WatchList? WatchList { get; set; }
}
