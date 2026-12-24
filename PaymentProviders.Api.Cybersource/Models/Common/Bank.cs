using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Bank
{
    [JsonProperty("account")]
    public Account? Account { get; set; }

    [JsonProperty("routingNumber")]
    public string? RoutingNumber { get; set; }

    [JsonProperty("iban")]
    public string? Iban { get; set; }

    [JsonProperty("swiftCode")]
    public string? SwiftCode { get; set; }

    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("accountAlias")]
    public AccountAlias? AccountAlias { get; set; }
}
