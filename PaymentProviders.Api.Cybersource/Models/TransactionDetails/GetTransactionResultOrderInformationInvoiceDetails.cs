using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultOrderInformationInvoiceDetails
{
    [JsonProperty("salesSlipNumber")]
    public long? SalesSlipNumber { get; set; }
}
