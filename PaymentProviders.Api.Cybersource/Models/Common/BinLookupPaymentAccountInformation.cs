using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BinLookupPaymentAccountInformation
{
    [JsonProperty("card")]
    public BinLookupPaymentAccountInformationCard? Card { get; set; }

    [JsonProperty("features")]
    public Features? Features { get; set; }

    [JsonProperty("network")]
    public PaymentAccountInformationNetwork? Network { get; set; }
}
