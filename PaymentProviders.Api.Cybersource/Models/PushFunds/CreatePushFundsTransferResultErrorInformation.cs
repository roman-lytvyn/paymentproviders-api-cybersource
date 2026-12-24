using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePushFundsTransferResultErrorInformation
{
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("details")]
    public List<CreatePushFundsTransferResultErrorInformationDetails>? Details { get; set; }
}
