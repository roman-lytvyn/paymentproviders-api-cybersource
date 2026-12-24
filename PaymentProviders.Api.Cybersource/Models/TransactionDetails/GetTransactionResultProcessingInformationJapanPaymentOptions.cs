using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultProcessingInformationJapanPaymentOptions
{
    [JsonProperty("paymentMethod")]
    public string? PaymentMethod { get; set; }

    [JsonProperty("terminalId")]
    public string? TerminalId { get; set; }

    [JsonProperty("businessName")]
    public string? BusinessName { get; set; }

    [JsonProperty("businessNameKatakana")]
    public string? BusinessNameKatakana { get; set; }

    [JsonProperty("businessNameEnglish")]
    public string? BusinessNameEnglish { get; set; }

    [JsonProperty("bonuses")]
    public List<Bonuses>? Bonuses { get; set; }

    [JsonProperty("firstBillingMonth")]
    public string? FirstBillingMonth { get; set; }

    [JsonProperty("numberOfInstallments")]
    public string? NumberOfInstallments { get; set; }

    [JsonProperty("preApprovalType")]
    public string? PreApprovalType { get; set; }
}
