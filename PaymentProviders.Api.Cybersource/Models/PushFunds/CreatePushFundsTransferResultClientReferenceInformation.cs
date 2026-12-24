using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePushFundsTransferResultClientReferenceInformation
{
    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("submitLocalDateTime")]
    public string? SubmitLocalDateTime { get; set; }
}
