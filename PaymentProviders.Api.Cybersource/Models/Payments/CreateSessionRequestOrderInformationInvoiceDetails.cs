using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSessionRequestOrderInformationInvoiceDetails
{
    [JsonProperty("costCenter")]
    public string? CostCenter { get; set; }

    [JsonProperty("productDescription")]
    public string? ProductDescription { get; set; }
}
