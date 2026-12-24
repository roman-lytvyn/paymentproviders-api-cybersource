using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ElectronicBenefitsTransfer
{
    [JsonProperty("category")]
    public string? Category { get; set; }

    [JsonProperty("voucherSerialNumber")]
    public string? VoucherSerialNumber { get; set; }
}
