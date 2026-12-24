using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCaseRiskInformation
{
    [JsonProperty("profile")]
    public Profile? Profile { get; set; }

    [JsonProperty("eventType")]
    public string? EventType { get; set; }

    [JsonProperty("buyerHistory")]
    public RiskInformationBuyerHistory? BuyerHistory { get; set; }

    [JsonProperty("auxiliaryData")]
    public List<AuxiliaryData>? AuxiliaryData { get; set; }

    [JsonProperty("store")]
    public RiskInformationStore? Store { get; set; }

    [JsonProperty("authenticationType")]
    public string? AuthenticationType { get; set; }

    [JsonProperty("pickupDays")]
    public decimal? PickupDays { get; set; }

    [JsonProperty("externalScore")]
    public RiskInformationExternalScore? ExternalScore { get; set; }
}
