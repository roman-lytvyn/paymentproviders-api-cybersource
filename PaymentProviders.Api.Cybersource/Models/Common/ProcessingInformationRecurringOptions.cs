using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ProcessingInformationRecurringOptions
{
    [JsonProperty("loanPayment")]
    public bool? LoanPayment { get; set; }
}
