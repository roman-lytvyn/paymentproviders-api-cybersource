using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePaymentResultClientReferenceInformation
{
    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("submitLocalDateTime")]
    public string? SubmitLocalDateTime { get; set; }

    [JsonProperty("ownerMerchantId")]
    public string? OwnerMerchantId { get; set; }
}
