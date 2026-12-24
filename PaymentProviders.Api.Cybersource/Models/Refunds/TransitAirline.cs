using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransitAirline
{
    [JsonProperty("isDomestic")]
    public string? IsDomestic { get; set; }

    [JsonProperty("bookingReferenceNumber")]
    public string? BookingReferenceNumber { get; set; }

    [JsonProperty("carrierName")]
    public string? CarrierName { get; set; }

    [JsonProperty("ticketIssuer")]
    public TicketIssuer? TicketIssuer { get; set; }

    [JsonProperty("ticketNumber")]
    public string? TicketNumber { get; set; }

    [JsonProperty("checkDigit")]
    public string? CheckDigit { get; set; }

    [JsonProperty("restrictedTicketIndicator")]
    public long? RestrictedTicketIndicator { get; set; }

    [JsonProperty("transactionType")]
    public long? TransactionType { get; set; }

    [JsonProperty("extendedPaymentCode")]
    public string? ExtendedPaymentCode { get; set; }

    [JsonProperty("passengerName")]
    public string? PassengerName { get; set; }

    [JsonProperty("customerCode")]
    public string? CustomerCode { get; set; }

    [JsonProperty("documentType")]
    public string? DocumentType { get; set; }

    [JsonProperty("documentNumber")]
    public string? DocumentNumber { get; set; }

    [JsonProperty("documentNumberOfParts")]
    public long? DocumentNumberOfParts { get; set; }

    [JsonProperty("invoiceNumber")]
    public string? InvoiceNumber { get; set; }

    [JsonProperty("invoiceDate")]
    public long? InvoiceDate { get; set; }

    [JsonProperty("additionalCharges")]
    public string? AdditionalCharges { get; set; }

    [JsonProperty("totalFeeAmount")]
    public string? TotalFeeAmount { get; set; }

    [JsonProperty("clearingSequence")]
    public string? ClearingSequence { get; set; }

    [JsonProperty("clearingCount")]
    public string? ClearingCount { get; set; }

    [JsonProperty("totalClearingAmount")]
    public string? TotalClearingAmount { get; set; }

    [JsonProperty("numberOfPassengers")]
    public long? NumberOfPassengers { get; set; }

    [JsonProperty("reservationSystemCode")]
    public string? ReservationSystemCode { get; set; }

    [JsonProperty("processIdentifier")]
    public string? ProcessIdentifier { get; set; }

    [JsonProperty("ticketIssueDate")]
    public string? TicketIssueDate { get; set; }

    [JsonProperty("electronicTicketIndicator")]
    public bool? ElectronicTicketIndicator { get; set; }

    [JsonProperty("originalTicketNumber")]
    public string? OriginalTicketNumber { get; set; }

    [JsonProperty("purchaseType")]
    public string? PurchaseType { get; set; }

    [JsonProperty("creditReasonIndicator")]
    public string? CreditReasonIndicator { get; set; }

    [JsonProperty("ticketChangeIndicator")]
    public string? TicketChangeIndicator { get; set; }

    [JsonProperty("planNumber")]
    public string? PlanNumber { get; set; }

    [JsonProperty("arrivalDate")]
    public string? ArrivalDate { get; set; }

    [JsonProperty("restrictedTicketDesciption")]
    public string? RestrictedTicketDesciption { get; set; }

    [JsonProperty("exchangeTicketAmount")]
    public string? ExchangeTicketAmount { get; set; }

    [JsonProperty("exchangeTicketFeeAmount")]
    public string? ExchangeTicketFeeAmount { get; set; }

    [JsonProperty("reservationType")]
    public string? ReservationType { get; set; }

    [JsonProperty("boardingFeeAmount")]
    public string? BoardingFeeAmount { get; set; }

    [JsonProperty("legs")]
    public List<Legs>? Legs { get; set; }

    [JsonProperty("ancillaryInformation")]
    public AirlineAncillaryInformation? AncillaryInformation { get; set; }

    [JsonProperty("flightType")]
    public string? FlightType { get; set; }

    [JsonProperty("insuranceAmount")]
    public string? InsuranceAmount { get; set; }

    [JsonProperty("frequentFlyerNumber")]
    public string? FrequentFlyerNumber { get; set; }

    [JsonProperty("thirdPartyStatus")]
    public string? ThirdPartyStatus { get; set; }

    [JsonProperty("passengerType")]
    public string? PassengerType { get; set; }

    [JsonProperty("totalInsuranceAmount")]
    public string? TotalInsuranceAmount { get; set; }
}
