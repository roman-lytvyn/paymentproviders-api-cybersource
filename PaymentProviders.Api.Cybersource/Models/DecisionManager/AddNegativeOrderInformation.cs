using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AddNegativeOrderInformation
{
    [JsonProperty("address")]
    public Address? Address { get; set; }

    [JsonProperty("billTo")]
    public AddNegativeOrderInformationBillTo? BillTo { get; set; }

    [JsonProperty("shipTo")]
    public AddNegativeOrderInformationShipTo? ShipTo { get; set; }

    [JsonProperty("lineItems")]
    public List<AddNegativeOrderInformationLineItems>? LineItems { get; set; }
}
