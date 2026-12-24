using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AutoRental
{
    [JsonProperty("noShowIndicator")]
    public bool? NoShowIndicator { get; set; }

    [JsonProperty("customerName")]
    public string? CustomerName { get; set; }

    [JsonProperty("vehicleClass")]
    public string? VehicleClass { get; set; }

    [JsonProperty("distanceTravelled")]
    public string? DistanceTravelled { get; set; }

    [JsonProperty("distanceUnit")]
    public string? DistanceUnit { get; set; }

    [JsonProperty("returnDateTime")]
    public string? ReturnDateTime { get; set; }

    [JsonProperty("rentalDateTime")]
    public string? RentalDateTime { get; set; }

    [JsonProperty("maxFreeDistance")]
    public string? MaxFreeDistance { get; set; }

    [JsonProperty("insuranceIndicator")]
    public bool? InsuranceIndicator { get; set; }

    [JsonProperty("programCode")]
    public string? ProgramCode { get; set; }

    [JsonProperty("returnAddress")]
    public ReturnAddress? ReturnAddress { get; set; }

    [JsonProperty("rentalAddress")]
    public RentalAddress? RentalAddress { get; set; }

    [JsonProperty("agreementNumber")]
    public string? AgreementNumber { get; set; }

    [JsonProperty("odometerReading")]
    public string? OdometerReading { get; set; }

    [JsonProperty("vehicleIdentificationNumber")]
    public string? VehicleIdentificationNumber { get; set; }

    [JsonProperty("companyId")]
    public string? CompanyId { get; set; }

    [JsonProperty("numberOfAdditionalDrivers")]
    public string? NumberOfAdditionalDrivers { get; set; }

    [JsonProperty("driverAge")]
    public string? DriverAge { get; set; }

    [JsonProperty("specialProgramCode")]
    public string? SpecialProgramCode { get; set; }

    [JsonProperty("vehicleMake")]
    public string? VehicleMake { get; set; }

    [JsonProperty("vehicleModel")]
    public string? VehicleModel { get; set; }

    [JsonProperty("timePeriod")]
    public string? TimePeriod { get; set; }

    [JsonProperty("commodityCode")]
    public string? CommodityCode { get; set; }

    [JsonProperty("customerServicePhoneNumber")]
    public string? CustomerServicePhoneNumber { get; set; }

    [JsonProperty("taxDetails")]
    public AutoRentalTaxDetails? TaxDetails { get; set; }

    [JsonProperty("insuranceAmount")]
    public string? InsuranceAmount { get; set; }

    [JsonProperty("oneWayDropOffAmount")]
    public string? OneWayDropOffAmount { get; set; }

    [JsonProperty("adjustedAmountIndicator")]
    public string? AdjustedAmountIndicator { get; set; }

    [JsonProperty("adjustedAmount")]
    public string? AdjustedAmount { get; set; }

    [JsonProperty("fuelCharges")]
    public string? FuelCharges { get; set; }

    [JsonProperty("weeklyRentalRate")]
    public string? WeeklyRentalRate { get; set; }

    [JsonProperty("dailyRentalRate")]
    public string? DailyRentalRate { get; set; }

    [JsonProperty("ratePerMile")]
    public string? RatePerMile { get; set; }

    [JsonProperty("mileageCharge")]
    public string? MileageCharge { get; set; }

    [JsonProperty("extraMileageCharge")]
    public string? ExtraMileageCharge { get; set; }

    [JsonProperty("lateFeeAmount")]
    public string? LateFeeAmount { get; set; }

    [JsonProperty("towingCharge")]
    public string? TowingCharge { get; set; }

    [JsonProperty("extraCharge")]
    public string? ExtraCharge { get; set; }

    [JsonProperty("gpsCharge")]
    public string? GpsCharge { get; set; }

    [JsonProperty("phoneCharge")]
    public string? PhoneCharge { get; set; }

    [JsonProperty("parkingViolationCharge")]
    public string? ParkingViolationCharge { get; set; }

    [JsonProperty("otherCharges")]
    public string? OtherCharges { get; set; }

    [JsonProperty("companyName")]
    public string? CompanyName { get; set; }

    [JsonProperty("affiliateName")]
    public string? AffiliateName { get; set; }
}
