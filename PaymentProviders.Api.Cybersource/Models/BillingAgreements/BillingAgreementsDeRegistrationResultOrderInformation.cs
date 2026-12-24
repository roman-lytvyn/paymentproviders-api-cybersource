using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsDeRegistrationResultOrderInformation
{
    [JsonProperty("billTo")]
    public BillingAgreementsDeRegistrationResultOrderInformationBillTo? BillTo { get; set; }

    [JsonProperty("shipTo")]
    public BillingAgreementsDeRegistrationResultOrderInformationShipTo? ShipTo { get; set; }
}
