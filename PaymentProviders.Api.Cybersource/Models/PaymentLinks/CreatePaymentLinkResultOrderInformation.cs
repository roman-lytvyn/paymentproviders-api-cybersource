using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePaymentLinkResultOrderInformation
{
    [JsonProperty("amountDetails")]
    public LinksOrderInformationAmountDetails? AmountDetails { get; set; }

    [JsonProperty("lineItems")]
    public List<CreatePaymentLinkOrderInformationLineItems>? LineItems { get; set; }
}
