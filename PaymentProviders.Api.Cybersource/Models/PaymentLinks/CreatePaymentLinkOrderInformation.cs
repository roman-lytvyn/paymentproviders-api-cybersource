using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePaymentLinkOrderInformation
{
    [JsonProperty("amountDetails")]
    public CreatePaymentLinkOrderInformationAmountDetails? AmountDetails { get; set; }

    [JsonProperty("lineItems")]
    public List<CreatePaymentLinkOrderInformationLineItems>? LineItems { get; set; }
}
