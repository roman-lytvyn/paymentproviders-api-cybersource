using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class DefaultPaymentInstrumentBuyerInformation
{
    [JsonProperty("companyTaxID")]
    public string? CompanyTaxID { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("dateOfBirth")]
    public string? DateOfBirth { get; set; }

    [JsonProperty("personalIdentification")]
    public List<DefaultPaymentInstrumentBuyerInformationPersonalIdentification>? PersonalIdentification { get; set; }
}
