using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class OrderInformationVouchers
{
    [JsonProperty("code")]
    public string? Code { get; set; }
}
