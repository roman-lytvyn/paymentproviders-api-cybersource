using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ReportFilters
{
    [JsonProperty("Application.Name")]
    public List<string>? ApplicationName { get; set; }

    [JsonProperty("firstName")]
    public List<string>? FirstName { get; set; }

    [JsonProperty("lastName")]
    public List<string>? LastName { get; set; }

    [JsonProperty("email")]
    public List<string>? Email { get; set; }
}
