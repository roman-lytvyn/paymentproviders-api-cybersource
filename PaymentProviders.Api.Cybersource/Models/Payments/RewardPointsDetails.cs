using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RewardPointsDetails
{
    [JsonProperty("pointsBeforeRedemption")]
    public string? PointsBeforeRedemption { get; set; }

    [JsonProperty("pointsValueBeforeRedemption")]
    public string? PointsValueBeforeRedemption { get; set; }

    [JsonProperty("pointsRedeemed")]
    public string? PointsRedeemed { get; set; }

    [JsonProperty("pointsValueRedeemed")]
    public string? PointsValueRedeemed { get; set; }

    [JsonProperty("pointsAfterRedemption")]
    public string? PointsAfterRedemption { get; set; }

    [JsonProperty("pointsValueAfterRedemption")]
    public string? PointsValueAfterRedemption { get; set; }
}
