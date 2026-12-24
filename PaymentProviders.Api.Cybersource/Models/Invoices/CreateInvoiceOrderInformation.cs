using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateInvoiceOrderInformation
{
    [JsonProperty("amountDetails")]
    public CreateInvoiceOrderInformationAmountDetails? AmountDetails { get; set; }

    [JsonProperty("lineItems")]
    public List<CreateInvoiceOrderInformationLineItems>? LineItems { get; set; }
}
