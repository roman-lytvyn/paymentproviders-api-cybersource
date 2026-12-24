using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePullFundsTransferBuyerInformation
{
    [JsonProperty("vatRegistrationNumber")]
    public string? VatRegistrationNumber { get; set; }
}
