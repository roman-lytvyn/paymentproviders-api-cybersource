using PaymentProviders.Api.Cybersource.Services;
using PaymentProviders.Api.Cybersource.Transport;

namespace PaymentProviders.Api.Cybersource;

public sealed partial class CybersourceApiClient
{
    public PaymentsService Payments { get; private set; } = null!;

    public ReversalsService Reversals { get; private set; } = null!;

    public CapturesService Captures { get; private set; } = null!;

    public RefundsService Refunds { get; private set; } = null!;

    public CreditsService Credits { get; private set; } = null!;

    public VoidsService Voids { get; private set; } = null!;

    public BillingAgreementsService BillingAgreements { get; private set; } = null!;

    public OrdersService Orders { get; private set; } = null!;

    public PaymentTokensService PaymentTokens { get; private set; } = null!;

    public TokensService Tokens { get; private set; } = null!;

    public NetworkTokensService NetworkTokens { get; private set; } = null!;

    public InstrumentIdentifiersService InstrumentIdentifiers { get; private set; } = null!;

    public PaymentInstrumentsService PaymentInstruments { get; private set; } = null!;

    public CustomersService Customers { get; private set; } = null!;

    public CustomerShippingAddressesService CustomerShippingAddresses { get; private set; } = null!;

    public CustomerPaymentInstrumentsService CustomerPaymentInstruments { get; private set; } = null!;

    public DecisionManagerService DecisionManager { get; private set; } = null!;

    public PayerAuthenticationService PayerAuthentication { get; private set; } = null!;

    public VerificationsService Verifications { get; private set; } = null!;

    public PayoutsService Payouts { get; private set; } = null!;

    public PushFundsService PushFunds { get; private set; } = null!;

    public PullFundsService PullFunds { get; private set; } = null!;

    public ForeignExchangeRatesService ForeignExchangeRates { get; private set; } = null!;

    public TransactionQueriesService TransactionQueries { get; private set; } = null!;

    public PlansService Plans { get; private set; } = null!;

    public SubscriptionsService Subscriptions { get; private set; } = null!;

    public SubscriptionFollowOnsService SubscriptionFollowOns { get; private set; } = null!;

    public BinLookupService BinLookup { get; private set; } = null!;

    public TransactionDetailsService TransactionDetails { get; private set; } = null!;

    public TransactionSearchService TransactionSearch { get; private set; } = null!;

    public ReportDownloadsService ReportDownloads { get; private set; } = null!;

    public ReportsService Reports { get; private set; } = null!;

    public ReportDefinitionsService ReportDefinitions { get; private set; } = null!;

    public ReportSubscriptionsService ReportSubscriptions { get; private set; } = null!;

    public InvoicesService Invoices { get; private set; } = null!;

    public InvoiceSettingsService InvoiceSettings { get; private set; } = null!;

    public MerchantDefinedFieldsService MerchantDefinedFields { get; private set; } = null!;

    public PaymentLinksService PaymentLinks { get; private set; } = null!;

    public TaxesService Taxes { get; private set; } = null!;

    public WebhookSetupService WebhookSetup { get; private set; } = null!;

    public WebhooksService Webhooks { get; private set; } = null!;

    public BankAccountValidationService BankAccountValidation { get; private set; } = null!;

    public OffersService Offers { get; private set; } = null!;

    private void CreateServices(CybersourceTransport transport)
    {
        Payments = new PaymentsService(transport);
        Reversals = new ReversalsService(transport);
        Captures = new CapturesService(transport);
        Refunds = new RefundsService(transport);
        Credits = new CreditsService(transport);
        Voids = new VoidsService(transport);
        BillingAgreements = new BillingAgreementsService(transport);
        Orders = new OrdersService(transport);
        PaymentTokens = new PaymentTokensService(transport);
        Tokens = new TokensService(transport);
        NetworkTokens = new NetworkTokensService(transport);
        InstrumentIdentifiers = new InstrumentIdentifiersService(transport);
        PaymentInstruments = new PaymentInstrumentsService(transport);
        Customers = new CustomersService(transport);
        CustomerShippingAddresses = new CustomerShippingAddressesService(transport);
        CustomerPaymentInstruments = new CustomerPaymentInstrumentsService(transport);
        DecisionManager = new DecisionManagerService(transport);
        PayerAuthentication = new PayerAuthenticationService(transport);
        Verifications = new VerificationsService(transport);
        Payouts = new PayoutsService(transport);
        PushFunds = new PushFundsService(transport);
        PullFunds = new PullFundsService(transport);
        ForeignExchangeRates = new ForeignExchangeRatesService(transport);
        TransactionQueries = new TransactionQueriesService(transport);
        Plans = new PlansService(transport);
        Subscriptions = new SubscriptionsService(transport);
        SubscriptionFollowOns = new SubscriptionFollowOnsService(transport);
        BinLookup = new BinLookupService(transport);
        TransactionDetails = new TransactionDetailsService(transport);
        TransactionSearch = new TransactionSearchService(transport);
        ReportDownloads = new ReportDownloadsService(transport);
        Reports = new ReportsService(transport);
        ReportDefinitions = new ReportDefinitionsService(transport);
        ReportSubscriptions = new ReportSubscriptionsService(transport);
        Invoices = new InvoicesService(transport);
        InvoiceSettings = new InvoiceSettingsService(transport);
        MerchantDefinedFields = new MerchantDefinedFieldsService(transport);
        PaymentLinks = new PaymentLinksService(transport);
        Taxes = new TaxesService(transport);
        WebhookSetup = new WebhookSetupService(transport);
        Webhooks = new WebhooksService(transport);
        BankAccountValidation = new BankAccountValidationService(transport);
        Offers = new OffersService(transport);
    }
}
