using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefreshPaymentStatusClientReferenceInformation
{
    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("reconciliationId")]
    public string? ReconciliationId { get; set; }
}
