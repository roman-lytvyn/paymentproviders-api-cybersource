using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RetrieveOrDeletePaymentTokenResultOrderInformation
{
    [JsonProperty("shipTo")]
    public RetrieveOrDeletePaymentTokenResultOrderInformationShipTo? ShipTo { get; set; }
}
