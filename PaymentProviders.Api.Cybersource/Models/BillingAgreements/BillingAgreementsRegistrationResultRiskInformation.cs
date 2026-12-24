using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsRegistrationResultRiskInformation
{
    [JsonProperty("processorResults")]
    public RiskInformationProcessorResults? ProcessorResults { get; set; }
}
