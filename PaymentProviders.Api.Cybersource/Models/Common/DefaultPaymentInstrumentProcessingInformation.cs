using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class DefaultPaymentInstrumentProcessingInformation
{
    [JsonProperty("billPaymentProgramEnabled")]
    public bool? BillPaymentProgramEnabled { get; set; }

    [JsonProperty("bankTransferOptions")]
    public DefaultPaymentInstrumentProcessingInformationBankTransferOptions? BankTransferOptions { get; set; }
}
