using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PayerAuthSetupPaymentInformation
{
    [JsonProperty("card")]
    public PayerAuthSetupPaymentInformationCard? Card { get; set; }

    [JsonProperty("tokenizedCard")]
    public PayerAuthSetupPaymentInformationTokenizedCard? TokenizedCard { get; set; }

    [JsonProperty("fluidData")]
    public PaymentInformationFluidData? FluidData { get; set; }

    [JsonProperty("customer")]
    public PayerAuthSetupPaymentInformationCustomer? Customer { get; set; }
}
