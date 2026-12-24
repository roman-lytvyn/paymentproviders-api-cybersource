using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefundPaymentPaymentInformationBank
{
    [JsonProperty("account")]
    public PaymentInformationBankAccount? Account { get; set; }

    [JsonProperty("routingNumber")]
    public string? RoutingNumber { get; set; }

    [JsonProperty("iban")]
    public string? Iban { get; set; }

    [JsonProperty("swiftCode")]
    public string? SwiftCode { get; set; }
}
