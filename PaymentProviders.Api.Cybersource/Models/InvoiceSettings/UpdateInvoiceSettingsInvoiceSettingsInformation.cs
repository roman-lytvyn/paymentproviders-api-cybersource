using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class UpdateInvoiceSettingsInvoiceSettingsInformation
{
    [JsonProperty("merchantLogo")]
    public string? MerchantLogo { get; set; }

    [JsonProperty("merchantDisplayName")]
    public string? MerchantDisplayName { get; set; }

    [JsonProperty("customEmailMessage")]
    public string? CustomEmailMessage { get; set; }

    [JsonProperty("enableReminders")]
    public bool? EnableReminders { get; set; }

    [JsonProperty("headerStyle")]
    public HeaderStyle? HeaderStyle { get; set; }

    [JsonProperty("deliveryLanguage")]
    public string? DeliveryLanguage { get; set; }

    [JsonProperty("defaultCurrencyCode")]
    public string? DefaultCurrencyCode { get; set; }

    [JsonProperty("payerAuthenticationInInvoicing")]
    public string? PayerAuthenticationInInvoicing { get; set; }

    [JsonProperty("showVatNumber")]
    public bool? ShowVatNumber { get; set; }

    [JsonProperty("vatRegistrationNumber")]
    public string? VatRegistrationNumber { get; set; }

    [JsonProperty("shipTo")]
    public bool? ShipTo { get; set; }

    [JsonProperty("phoneNumber")]
    public bool? PhoneNumber { get; set; }

    [JsonProperty("email")]
    public bool? Email { get; set; }

    [JsonProperty("enableMerchantEmailNotifications")]
    public bool? EnableMerchantEmailNotifications { get; set; }

    [JsonProperty("merchantEmail")]
    public string? MerchantEmail { get; set; }

    [JsonProperty("customLabels")]
    public List<CustomLabels>? CustomLabels { get; set; }

    [JsonProperty("customRedirectUrls")]
    public CustomRedirectUrls? CustomRedirectUrls { get; set; }
}
