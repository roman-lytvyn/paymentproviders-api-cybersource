using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BinLookup
{
    [JsonProperty("paymentAccountInformation")]
    public BinLookupPaymentAccountInformation? PaymentAccountInformation { get; set; }

    [JsonProperty("issuerInformation")]
    public BinLookupIssuerInformation? IssuerInformation { get; set; }
}
