using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSessionRequestTravelInformation
{
    [JsonProperty("autoRental")]
    public TravelInformationAutoRental? AutoRental { get; set; }
}
