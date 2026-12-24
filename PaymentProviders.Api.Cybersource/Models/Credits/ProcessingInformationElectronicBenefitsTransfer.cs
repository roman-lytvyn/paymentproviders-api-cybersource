using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ProcessingInformationElectronicBenefitsTransfer
{
    [JsonProperty("category")]
    public string? Category { get; set; }
}
