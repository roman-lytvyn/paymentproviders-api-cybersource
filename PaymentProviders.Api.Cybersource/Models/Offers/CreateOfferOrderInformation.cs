using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOfferOrderInformation
{
    [JsonProperty("amountDetails")]
    public CreateOfferOrderInformationAmountDetails? AmountDetails { get; set; }

    [JsonProperty("currencyConversion")]
    public OrderInformationCurrencyConversion? CurrencyConversion { get; set; }
}
