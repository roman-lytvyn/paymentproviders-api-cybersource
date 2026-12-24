using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateInvoiceResultOrderInformation
{
    [JsonProperty("amountDetails")]
    public CreateInvoiceResultOrderInformationAmountDetails? AmountDetails { get; set; }

    [JsonProperty("lineItems")]
    public List<CreateInvoiceOrderInformationLineItems>? LineItems { get; set; }
}
