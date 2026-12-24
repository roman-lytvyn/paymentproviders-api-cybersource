using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetInvoiceResponse
{
    [JsonProperty("_links")]
    public GetAllInvoicesResultLinks? Links { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("customerInformation")]
    public CreateInvoiceCustomerInformation? CustomerInformation { get; set; }

    [JsonProperty("processingInformation")]
    public CreateInvoiceProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("invoiceInformation")]
    public CreateInvoiceResultInvoiceInformation? InvoiceInformation { get; set; }

    [JsonProperty("orderInformation")]
    public CreateInvoiceResultOrderInformation? OrderInformation { get; set; }

    [JsonProperty("merchantDefinedFieldValuesWithDefinition")]
    public List<MerchantDefinedFieldValuesWithDefinition>? MerchantDefinedFieldValuesWithDefinition { get; set; }

    [JsonProperty("invoiceHistory")]
    public List<InvoiceHistory>? InvoiceHistory { get; set; }
}
