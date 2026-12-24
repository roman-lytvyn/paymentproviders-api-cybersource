using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TravelInformationAutoRental
{
    [JsonProperty("companyName")]
    public string? CompanyName { get; set; }

    [JsonProperty("affiliateName")]
    public string? AffiliateName { get; set; }

    [JsonProperty("rentalAddress")]
    public RentalAddress? RentalAddress { get; set; }

    [JsonProperty("returnAddress")]
    public ReturnAddress? ReturnAddress { get; set; }

    [JsonProperty("returnDateTime")]
    public string? ReturnDateTime { get; set; }

    [JsonProperty("rentalDateTime")]
    public string? RentalDateTime { get; set; }

    [JsonProperty("customerName")]
    public string? CustomerName { get; set; }
}
