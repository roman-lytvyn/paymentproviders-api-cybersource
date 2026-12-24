using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CustomerAccount
{
    [JsonProperty("lastChangeDate")]
    public string? LastChangeDate { get; set; }

    [JsonProperty("creationHistory")]
    public string? CreationHistory { get; set; }

    [JsonProperty("modificationHistory")]
    public string? ModificationHistory { get; set; }

    [JsonProperty("passwordHistory")]
    public string? PasswordHistory { get; set; }

    [JsonProperty("createDate")]
    public string? CreateDate { get; set; }

    [JsonProperty("passwordChangeDate")]
    public string? PasswordChangeDate { get; set; }

    [JsonProperty("previousLogin")]
    public PreviousLogin? PreviousLogin { get; set; }

    [JsonProperty("previousOrder")]
    public PreviousOrder? PreviousOrder { get; set; }

    [JsonProperty("paymentMethodsCount")]
    public decimal? PaymentMethodsCount { get; set; }

    [JsonProperty("totalOrdersCount")]
    public decimal? TotalOrdersCount { get; set; }

    [JsonProperty("proofOfIdReceived")]
    public bool? ProofOfIdReceived { get; set; }

    [JsonProperty("lastEmailChangeDate")]
    public string? LastEmailChangeDate { get; set; }
}
