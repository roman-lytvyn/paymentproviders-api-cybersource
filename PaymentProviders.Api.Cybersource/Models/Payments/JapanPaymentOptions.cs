using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class JapanPaymentOptions
{
    [JsonProperty("paymentMethod")]
    public string? PaymentMethod { get; set; }

    [JsonProperty("bonuses")]
    public List<Bonuses>? Bonuses { get; set; }

    [JsonProperty("preapprovalType")]
    public string? PreapprovalType { get; set; }

    [JsonProperty("installments")]
    public string? Installments { get; set; }

    [JsonProperty("terminalId")]
    public string? TerminalId { get; set; }

    [JsonProperty("firstBillingMonth")]
    public string? FirstBillingMonth { get; set; }

    [JsonProperty("businessName")]
    public string? BusinessName { get; set; }

    [JsonProperty("businessNameKatakana")]
    public string? BusinessNameKatakana { get; set; }

    [JsonProperty("jis2TrackData")]
    public string? Jis2TrackData { get; set; }

    [JsonProperty("businessNameAlphaNumeric")]
    public string? BusinessNameAlphaNumeric { get; set; }
}
