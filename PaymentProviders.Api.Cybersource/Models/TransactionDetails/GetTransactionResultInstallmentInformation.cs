using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultInstallmentInformation
{
    [JsonProperty("numberOfInstallments")]
    public string? NumberOfInstallments { get; set; }

    [JsonProperty("identifier")]
    public string? Identifier { get; set; }
}
