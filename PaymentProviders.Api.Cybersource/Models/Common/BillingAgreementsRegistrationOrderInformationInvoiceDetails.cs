using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsRegistrationOrderInformationInvoiceDetails
{
    [JsonProperty("productDescription")]
    public string? ProductDescription { get; set; }
}
