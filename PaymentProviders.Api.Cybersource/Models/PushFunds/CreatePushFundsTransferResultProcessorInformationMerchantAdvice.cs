using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePushFundsTransferResultProcessorInformationMerchantAdvice
{
    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("codeRaw")]
    public string? CodeRaw { get; set; }
}
