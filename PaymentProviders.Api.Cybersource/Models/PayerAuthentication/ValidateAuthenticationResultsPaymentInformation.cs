using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ValidateAuthenticationResultsPaymentInformation
{
    [JsonProperty("card")]
    public ValidateAuthenticationResultsPaymentInformationCard? Card { get; set; }

    [JsonProperty("tokenizedCard")]
    public ValidateAuthenticationResultsPaymentInformationTokenizedCard? TokenizedCard { get; set; }

    [JsonProperty("fluidData")]
    public ValidateAuthenticationResultsPaymentInformationFluidData? FluidData { get; set; }

    [JsonProperty("customer")]
    public CheckPayerAuthEnrollmentPaymentInformationCustomer? Customer { get; set; }
}
