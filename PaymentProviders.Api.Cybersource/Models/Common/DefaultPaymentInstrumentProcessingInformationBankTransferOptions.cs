using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class DefaultPaymentInstrumentProcessingInformationBankTransferOptions
{
    [JsonProperty("SECCode")]
    public string? SECCode { get; set; }
}
