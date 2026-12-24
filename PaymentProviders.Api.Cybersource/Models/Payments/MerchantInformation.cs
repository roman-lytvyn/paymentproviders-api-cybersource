using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class MerchantInformation
{
    [JsonProperty("merchantDescriptor")]
    public MerchantDescriptor? MerchantDescriptor { get; set; }

    [JsonProperty("domainName")]
    public string? DomainName { get; set; }

    [JsonProperty("salesOrganizationId")]
    public string? SalesOrganizationId { get; set; }

    [JsonProperty("categoryCode")]
    public long? CategoryCode { get; set; }

    [JsonProperty("categoryCodeDomestic")]
    public long? CategoryCodeDomestic { get; set; }

    [JsonProperty("taxId")]
    public string? TaxId { get; set; }

    [JsonProperty("vatRegistrationNumber")]
    public string? VatRegistrationNumber { get; set; }

    [JsonProperty("cardAcceptorReferenceNumber")]
    public string? CardAcceptorReferenceNumber { get; set; }

    [JsonProperty("transactionLocalDateTime")]
    public string? TransactionLocalDateTime { get; set; }

    [JsonProperty("serviceFeeDescriptor")]
    public ServiceFeeDescriptor? ServiceFeeDescriptor { get; set; }

    [JsonProperty("cancelUrl")]
    public string? CancelUrl { get; set; }

    [JsonProperty("successUrl")]
    public string? SuccessUrl { get; set; }

    [JsonProperty("failureUrl")]
    public string? FailureUrl { get; set; }

    [JsonProperty("returnUrl")]
    public string? ReturnUrl { get; set; }

    [JsonProperty("partnerIdCode")]
    public string? PartnerIdCode { get; set; }

    [JsonProperty("serviceLocation")]
    public ServiceLocation? ServiceLocation { get; set; }

    [JsonProperty("noteToBuyer")]
    public string? NoteToBuyer { get; set; }

    [JsonProperty("merchantName")]
    public string? MerchantName { get; set; }
}
