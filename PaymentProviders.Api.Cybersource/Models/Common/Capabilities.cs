using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Capabilities
{
    [JsonProperty("deviceBindingSupported")]
    public bool? DeviceBindingSupported { get; set; }

    [JsonProperty("cardholderVerificationSupported")]
    public bool? CardholderVerificationSupported { get; set; }

    [JsonProperty("trustedBeneficiaryEnrollmentSupported")]
    public bool? TrustedBeneficiaryEnrollmentSupported { get; set; }

    [JsonProperty("delegatedAuthenticationSupported")]
    public bool? DelegatedAuthenticationSupported { get; set; }

    [JsonProperty("oboDeviceBindingSupported")]
    public bool? OboDeviceBindingSupported { get; set; }

    [JsonProperty("tokenLcmNotificationsSupported")]
    public bool? TokenLcmNotificationsSupported { get; set; }

    [JsonProperty("fpanLcmNotificationsSupported")]
    public bool? FpanLcmNotificationsSupported { get; set; }
}
