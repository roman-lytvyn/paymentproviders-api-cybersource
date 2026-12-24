using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsRegistrationOrderInformation
{
    [JsonProperty("amountDetails")]
    public BillingAgreementsRegistrationOrderInformationAmountDetails? AmountDetails { get; set; }

    [JsonProperty("invoiceDetails")]
    public BillingAgreementsRegistrationOrderInformationInvoiceDetails? InvoiceDetails { get; set; }

    [JsonProperty("billTo")]
    public BillingAgreementsRegistrationOrderInformationBillTo? BillTo { get; set; }
}
