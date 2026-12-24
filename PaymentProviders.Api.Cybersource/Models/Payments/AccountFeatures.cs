using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AccountFeatures
{
    [JsonProperty("accountType")]
    public string? AccountType { get; set; }

    [JsonProperty("accountStatus")]
    public string? AccountStatus { get; set; }

    [JsonProperty("balances")]
    public List<Balances>? Balances { get; set; }

    [JsonProperty("balanceAmount")]
    public string? BalanceAmount { get; set; }

    [JsonProperty("balanceAmountType")]
    public string? BalanceAmountType { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("balanceSign")]
    public string? BalanceSign { get; set; }

    [JsonProperty("affluenceIndicator")]
    public string? AffluenceIndicator { get; set; }

    [JsonProperty("category")]
    public string? Category { get; set; }

    [JsonProperty("commercial")]
    public string? Commercial { get; set; }

    [JsonProperty("group")]
    public string? Group { get; set; }

    [JsonProperty("healthCare")]
    public string? HealthCare { get; set; }

    [JsonProperty("payroll")]
    public string? Payroll { get; set; }

    [JsonProperty("level3Eligible")]
    public string? Level3Eligible { get; set; }

    [JsonProperty("pinlessDebit")]
    public string? PinlessDebit { get; set; }

    [JsonProperty("signatureDebit")]
    public string? SignatureDebit { get; set; }

    [JsonProperty("prepaid")]
    public string? Prepaid { get; set; }

    [JsonProperty("regulated")]
    public string? Regulated { get; set; }

    [JsonProperty("accountHolderType")]
    public string? AccountHolderType { get; set; }
}
