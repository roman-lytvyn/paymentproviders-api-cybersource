using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class VerifyCustomerAddressOrderInformation
{
    [JsonProperty("billTo")]
    public VerifyCustomerAddressOrderInformationBillTo? BillTo { get; set; }

    [JsonProperty("shipTo")]
    public VerifyCustomerAddressOrderInformationShipTo? ShipTo { get; set; }

    [JsonProperty("lineItems")]
    public List<VerifyCustomerAddressOrderInformationLineItems>? LineItems { get; set; }
}
