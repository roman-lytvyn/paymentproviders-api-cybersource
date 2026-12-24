using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetInvoiceSettingsResultMerchantInformation
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("phone")]
    public string? Phone { get; set; }

    [JsonProperty("addressDetails")]
    public AddressDetails? AddressDetails { get; set; }
}
