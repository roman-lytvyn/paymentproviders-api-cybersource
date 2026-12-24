using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BuyerInformation
{
    [JsonProperty("merchantCustomerId")]
    public string? MerchantCustomerId { get; set; }

    [JsonProperty("customerAccountId")]
    public string? CustomerAccountId { get; set; }

    [JsonProperty("dateOfBirth")]
    public string? DateOfBirth { get; set; }

    [JsonProperty("vatRegistrationNumber")]
    public string? VatRegistrationNumber { get; set; }

    [JsonProperty("companyTaxId")]
    public string? CompanyTaxId { get; set; }

    [JsonProperty("personalIdentification")]
    public List<PersonalIdentification>? PersonalIdentification { get; set; }

    [JsonProperty("hashedPassword")]
    public string? HashedPassword { get; set; }

    [JsonProperty("gender")]
    public string? Gender { get; set; }

    [JsonProperty("language")]
    public string? Language { get; set; }

    [JsonProperty("noteToSeller")]
    public string? NoteToSeller { get; set; }

    [JsonProperty("mobilePhone")]
    public long? MobilePhone { get; set; }

    [JsonProperty("walletId")]
    public string? WalletId { get; set; }

    [JsonProperty("loyalty")]
    public Loyalty? Loyalty { get; set; }
}
