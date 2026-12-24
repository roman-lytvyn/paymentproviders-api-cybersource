using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateInvoiceRequest
{
    [JsonProperty("clientReferenceInformation")]
    public CreateInvoiceClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("customerInformation")]
    public CreateInvoiceCustomerInformation? CustomerInformation { get; set; }

    [JsonProperty("processingInformation")]
    public CreateInvoiceProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("invoiceInformation")]
    public CreateInvoiceInvoiceInformation? InvoiceInformation { get; set; }

    [JsonProperty("orderInformation")]
    public CreateInvoiceOrderInformation? OrderInformation { get; set; }

    [JsonProperty("merchantDefinedFieldValues")]
    public List<MerchantDefinedFieldValues>? MerchantDefinedFieldValues { get; set; }
}
