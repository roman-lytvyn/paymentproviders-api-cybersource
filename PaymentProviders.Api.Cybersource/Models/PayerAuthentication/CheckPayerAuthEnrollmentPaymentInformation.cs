using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CheckPayerAuthEnrollmentPaymentInformation
{
    [JsonProperty("card")]
    public PayerAuthSetupPaymentInformationCard? Card { get; set; }

    [JsonProperty("tokenizedCard")]
    public CheckPayerAuthEnrollmentPaymentInformationTokenizedCard? TokenizedCard { get; set; }

    [JsonProperty("fluidData")]
    public PaymentInformationFluidData? FluidData { get; set; }

    [JsonProperty("customer")]
    public CheckPayerAuthEnrollmentPaymentInformationCustomer? Customer { get; set; }
}
