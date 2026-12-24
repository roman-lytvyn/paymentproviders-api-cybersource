using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ValidateExportComplianceRequest
{
    [JsonProperty("clientReferenceInformation")]
    public CreateBundledDecisionManagerCaseResultClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("orderInformation")]
    public ValidateExportComplianceOrderInformation? OrderInformation { get; set; }

    [JsonProperty("buyerInformation")]
    public VerifyCustomerAddressBuyerInformation? BuyerInformation { get; set; }

    [JsonProperty("deviceInformation")]
    public ValidateExportComplianceDeviceInformation? DeviceInformation { get; set; }

    [JsonProperty("exportComplianceInformation")]
    public ExportComplianceInformation? ExportComplianceInformation { get; set; }
}
