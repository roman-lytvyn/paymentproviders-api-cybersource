using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePushFundsTransferResultRecipientInformation
{
    [JsonProperty("card")]
    public CreatePushFundsTransferResultRecipientInformationCard? Card { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }
}
