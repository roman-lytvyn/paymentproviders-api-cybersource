using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Lodging
{
    [JsonProperty("checkInDate")]
    public string? CheckInDate { get; set; }

    [JsonProperty("checkOutDate")]
    public string? CheckOutDate { get; set; }

    [JsonProperty("room")]
    public List<Room>? Room { get; set; }

    [JsonProperty("smokingPreference")]
    public string? SmokingPreference { get; set; }

    [JsonProperty("numberOfRooms")]
    public long? NumberOfRooms { get; set; }

    [JsonProperty("numberOfGuests")]
    public long? NumberOfGuests { get; set; }

    [JsonProperty("roomBedType")]
    public string? RoomBedType { get; set; }

    [JsonProperty("roomTaxType")]
    public string? RoomTaxType { get; set; }

    [JsonProperty("roomRateType")]
    public string? RoomRateType { get; set; }

    [JsonProperty("guestName")]
    public string? GuestName { get; set; }

    [JsonProperty("customerServicePhoneNumber")]
    public string? CustomerServicePhoneNumber { get; set; }

    [JsonProperty("corporateClientCode")]
    public string? CorporateClientCode { get; set; }

    [JsonProperty("additionalDiscountAmount")]
    public string? AdditionalDiscountAmount { get; set; }

    [JsonProperty("roomLocation")]
    public string? RoomLocation { get; set; }

    [JsonProperty("specialProgramCode")]
    public string? SpecialProgramCode { get; set; }

    [JsonProperty("totalTaxAmount")]
    public string? TotalTaxAmount { get; set; }

    [JsonProperty("prepaidCost")]
    public string? PrepaidCost { get; set; }

    [JsonProperty("foodAndBeverageCost")]
    public string? FoodAndBeverageCost { get; set; }

    [JsonProperty("roomTaxAmount")]
    public string? RoomTaxAmount { get; set; }

    [JsonProperty("adjustmentAmount")]
    public string? AdjustmentAmount { get; set; }

    [JsonProperty("phoneCost")]
    public string? PhoneCost { get; set; }

    [JsonProperty("restaurantCost")]
    public string? RestaurantCost { get; set; }

    [JsonProperty("roomServiceCost")]
    public string? RoomServiceCost { get; set; }

    [JsonProperty("miniBarCost")]
    public string? MiniBarCost { get; set; }

    [JsonProperty("laundryCost")]
    public string? LaundryCost { get; set; }

    [JsonProperty("miscellaneousCost")]
    public string? MiscellaneousCost { get; set; }

    [JsonProperty("giftShopCost")]
    public string? GiftShopCost { get; set; }

    [JsonProperty("movieCost")]
    public string? MovieCost { get; set; }

    [JsonProperty("healthClubCost")]
    public string? HealthClubCost { get; set; }

    [JsonProperty("valetParkingCost")]
    public string? ValetParkingCost { get; set; }

    [JsonProperty("cashDisbursementCost")]
    public string? CashDisbursementCost { get; set; }

    [JsonProperty("nonRoomCost")]
    public string? NonRoomCost { get; set; }

    [JsonProperty("businessCenterCost")]
    public string? BusinessCenterCost { get; set; }

    [JsonProperty("loungeBarCost")]
    public string? LoungeBarCost { get; set; }

    [JsonProperty("transportationCost")]
    public string? TransportationCost { get; set; }

    [JsonProperty("gratuityAmount")]
    public string? GratuityAmount { get; set; }

    [JsonProperty("conferenceRoomCost")]
    public string? ConferenceRoomCost { get; set; }

    [JsonProperty("audioVisualCost")]
    public string? AudioVisualCost { get; set; }

    [JsonProperty("banquestCost")]
    public string? BanquestCost { get; set; }

    [JsonProperty("nonRoomTaxAmount")]
    public string? NonRoomTaxAmount { get; set; }

    [JsonProperty("earlyCheckOutCost")]
    public string? EarlyCheckOutCost { get; set; }

    [JsonProperty("internetAccessCost")]
    public string? InternetAccessCost { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("hotelName")]
    public string? HotelName { get; set; }

    [JsonProperty("checkInDateTime")]
    public string? CheckInDateTime { get; set; }

    [JsonProperty("checkOutDateTime")]
    public string? CheckOutDateTime { get; set; }
}
