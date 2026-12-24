using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOfferResultOrderInformation
{
    [JsonProperty("currencyConversion")]
    public CreateOfferResultOrderInformationCurrencyConversion? CurrencyConversion { get; set; }
}
