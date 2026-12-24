using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultPaymentInformation
{
    [JsonProperty("paymentType")]
    public GetTransactionResultPaymentInformationPaymentType? PaymentType { get; set; }

    [JsonProperty("eWallet")]
    public RefreshPaymentStatusResultPaymentInformationEWallet? EWallet { get; set; }

    [JsonProperty("customer")]
    public GetTransactionResultPaymentInformationCustomer? Customer { get; set; }

    [JsonProperty("card")]
    public GetTransactionResultPaymentInformationCard? Card { get; set; }

    [JsonProperty("brands")]
    public List<PaymentInformationBrands>? Brands { get; set; }

    [JsonProperty("features")]
    public PaymentInformationFeatures? Features { get; set; }

    [JsonProperty("invoice")]
    public Invoice? Invoice { get; set; }

    [JsonProperty("network")]
    public PaymentInformationNetwork? Network { get; set; }

    [JsonProperty("issuerInformation")]
    public PaymentInformationIssuerInformation? IssuerInformation { get; set; }

    [JsonProperty("bank")]
    public GetTransactionResultPaymentInformationBank? Bank { get; set; }

    [JsonProperty("accountFeatures")]
    public GetTransactionResultPaymentInformationAccountFeatures? AccountFeatures { get; set; }

    [JsonProperty("paymentInstrument")]
    public CreatePaymentResultTokenInformationPaymentInstrument? PaymentInstrument { get; set; }

    [JsonProperty("instrumentIdentifier")]
    public GetTransactionResultPaymentInformationInstrumentIdentifier? InstrumentIdentifier { get; set; }

    [JsonProperty("shippingAddress")]
    public CreatePaymentResultTokenInformationShippingAddress? ShippingAddress { get; set; }

    [JsonProperty("fluidData")]
    public GetTransactionResultPaymentInformationFluidData? FluidData { get; set; }
}
