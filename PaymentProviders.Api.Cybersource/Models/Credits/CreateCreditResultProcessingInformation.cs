using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateCreditResultProcessingInformation
{
    [JsonProperty("bankTransferOptions")]
    public CreateCreditResultProcessingInformationBankTransferOptions? BankTransferOptions { get; set; }

    [JsonProperty("enhancedDataEnabled")]
    public bool? EnhancedDataEnabled { get; set; }
}
