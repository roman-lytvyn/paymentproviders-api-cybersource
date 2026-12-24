using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Transactions
{
    [JsonProperty("merchantInformation")]
    public TransactionsMerchantInformation? MerchantInformation { get; set; }

    [JsonProperty("orderInformation")]
    public TransactionsOrderInformation? OrderInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public TransactionsPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("acquirerInformation")]
    public TransactionsAcquirerInformation? AcquirerInformation { get; set; }

    [JsonProperty("processingInformation")]
    public TransactionsProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("processorInformation")]
    public TransactionsProcessorInformation? ProcessorInformation { get; set; }
}
