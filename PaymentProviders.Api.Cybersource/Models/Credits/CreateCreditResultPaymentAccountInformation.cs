using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateCreditResultPaymentAccountInformation
{
    [JsonProperty("card")]
    public PaymentAccountInformationCard? Card { get; set; }
}
