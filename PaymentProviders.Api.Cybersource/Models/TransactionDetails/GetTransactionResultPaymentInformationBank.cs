using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultPaymentInformationBank
{
    [JsonProperty("routingNumber")]
    public string? RoutingNumber { get; set; }

    [JsonProperty("branchCode")]
    public string? BranchCode { get; set; }

    [JsonProperty("swiftCode")]
    public string? SwiftCode { get; set; }

    [JsonProperty("bankCode")]
    public string? BankCode { get; set; }

    [JsonProperty("iban")]
    public string? Iban { get; set; }

    [JsonProperty("account")]
    public PaymentInformationBankAccount5? Account { get; set; }

    [JsonProperty("mandate")]
    public BankMandate? Mandate { get; set; }
}
