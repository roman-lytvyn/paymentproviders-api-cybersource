using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TokenizeTokenInformationCustomer
{
    [JsonProperty("_links")]
    public CustomerLinks? Links { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("objectInformation")]
    public ObjectInformation? ObjectInformation { get; set; }

    [JsonProperty("buyerInformation")]
    public CustomerBuyerInformation? BuyerInformation { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public CustomerClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("merchantDefinedInformation")]
    public List<CustomerMerchantDefinedInformation>? MerchantDefinedInformation { get; set; }

    [JsonProperty("defaultPaymentInstrument")]
    public DefaultPaymentInstrument? DefaultPaymentInstrument { get; set; }

    [JsonProperty("defaultShippingAddress")]
    public DefaultShippingAddress? DefaultShippingAddress { get; set; }

    [JsonProperty("metadata")]
    public Metadata? Metadata { get; set; }

    [JsonProperty("_embedded")]
    public CustomerEmbedded? Embedded { get; set; }
}
