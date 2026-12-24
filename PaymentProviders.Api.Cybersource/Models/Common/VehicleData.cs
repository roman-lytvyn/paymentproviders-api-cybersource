using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class VehicleData
{
    [JsonProperty("connectorType")]
    public string? ConnectorType { get; set; }

    [JsonProperty("chargingReasonCode")]
    public string? ChargingReasonCode { get; set; }
}
