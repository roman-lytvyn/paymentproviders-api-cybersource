using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateInvoiceClientReferenceInformation
{
    [JsonProperty("partner")]
    public CreateInvoiceClientReferenceInformationPartner? Partner { get; set; }
}
