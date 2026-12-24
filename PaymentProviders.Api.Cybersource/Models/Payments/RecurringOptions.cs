using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RecurringOptions
{
    [JsonProperty("loanPayment")]
    public bool? LoanPayment { get; set; }

    [JsonProperty("firstRecurringPayment")]
    public bool? FirstRecurringPayment { get; set; }
}
