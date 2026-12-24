using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOfferResultOrderInformationCurrencyConversion
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("reconciliationId")]
    public string? ReconciliationId { get; set; }

    [JsonProperty("offer")]
    public List<Offer>? Offer { get; set; }

    [JsonProperty("disclaimer")]
    public string? Disclaimer { get; set; }
}
