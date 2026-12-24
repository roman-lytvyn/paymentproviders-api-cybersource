using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class DomesticNationalNet
{
    [JsonProperty("reimbursementFeeBaseAmount")]
    public string? ReimbursementFeeBaseAmount { get; set; }
}
