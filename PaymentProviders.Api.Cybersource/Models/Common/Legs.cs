using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Legs
{
    [JsonProperty("carrierCode")]
    public string? CarrierCode { get; set; }

    [JsonProperty("flightNumber")]
    public string? FlightNumber { get; set; }

    [JsonProperty("originatingAirportCode")]
    public string? OriginatingAirportCode { get; set; }

    [JsonProperty("class")]
    public string? Class { get; set; }

    [JsonProperty("stopoverIndicator")]
    public long? StopoverIndicator { get; set; }

    [JsonProperty("departureDate")]
    public long? DepartureDate { get; set; }

    [JsonProperty("destinationAirportCode")]
    public string? DestinationAirportCode { get; set; }

    [JsonProperty("fareBasis")]
    public string? FareBasis { get; set; }

    [JsonProperty("departTaxAmount")]
    public string? DepartTaxAmount { get; set; }

    [JsonProperty("conjunctionTicket")]
    public string? ConjunctionTicket { get; set; }

    [JsonProperty("exchangeTicketNumber")]
    public string? ExchangeTicketNumber { get; set; }

    [JsonProperty("couponNumber")]
    public string? CouponNumber { get; set; }

    [JsonProperty("departureTime")]
    public long? DepartureTime { get; set; }

    [JsonProperty("departureTimeMeridian")]
    public string? DepartureTimeMeridian { get; set; }

    [JsonProperty("arrivalTime")]
    public long? ArrivalTime { get; set; }

    [JsonProperty("arrivalTimeMeridian")]
    public string? ArrivalTimeMeridian { get; set; }

    [JsonProperty("endorsementsRestrictions")]
    public string? EndorsementsRestrictions { get; set; }

    [JsonProperty("totalFareAmount")]
    public string? TotalFareAmount { get; set; }

    [JsonProperty("feeAmount")]
    public string? FeeAmount { get; set; }

    [JsonProperty("taxAmount")]
    public string? TaxAmount { get; set; }
}
