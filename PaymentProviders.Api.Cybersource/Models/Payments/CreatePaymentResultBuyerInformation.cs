using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePaymentResultBuyerInformation
{
    [JsonProperty("merchantCustomerId")]
    public string? MerchantCustomerId { get; set; }

    [JsonProperty("dateOfBirth")]
    public string? DateOfBirth { get; set; }

    [JsonProperty("vatRegistrationNumber")]
    public string? VatRegistrationNumber { get; set; }

    [JsonProperty("personalIdentification")]
    public List<PersonalIdentification>? PersonalIdentification { get; set; }

    [JsonProperty("taxId")]
    public string? TaxId { get; set; }

    [JsonProperty("loginId")]
    public string? LoginId { get; set; }
}
