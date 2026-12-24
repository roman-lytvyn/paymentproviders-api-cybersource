using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePullFundsTransferProcessingInformationRecurringOptions
{
    [JsonProperty("firstRecurringPayment")]
    public bool? FirstRecurringPayment { get; set; }
}
