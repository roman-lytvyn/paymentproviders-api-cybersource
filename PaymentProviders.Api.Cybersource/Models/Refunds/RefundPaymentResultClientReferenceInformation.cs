using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefundPaymentResultClientReferenceInformation
{
    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("submitLocalDateTime")]
    public string? SubmitLocalDateTime { get; set; }

    [JsonProperty("ownerMerchantId")]
    public string? OwnerMerchantId { get; set; }

    [JsonProperty("returnReconciliationId")]
    public string? ReturnReconciliationId { get; set; }
}
