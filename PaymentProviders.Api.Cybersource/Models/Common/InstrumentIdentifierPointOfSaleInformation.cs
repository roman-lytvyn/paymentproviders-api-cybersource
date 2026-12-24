using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class InstrumentIdentifierPointOfSaleInformation
{
    [JsonProperty("emvTags")]
    public List<EmvTags>? EmvTags { get; set; }
}
