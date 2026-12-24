using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ValidateExportComplianceOrderInformation
{
    [JsonProperty("billTo")]
    public ValidateExportComplianceOrderInformationBillTo? BillTo { get; set; }

    [JsonProperty("shipTo")]
    public ValidateExportComplianceOrderInformationShipTo? ShipTo { get; set; }

    [JsonProperty("lineItems")]
    public List<ValidateExportComplianceOrderInformationLineItems>? LineItems { get; set; }
}
