namespace PaymentProviders.Api.Cybersource.IntegrationTests;

/// <summary>Recurring billing: plans, subscriptions and the customer they bill.</summary>
public class RecurringBillingTests : TestsBase
{
	private static CreatePlanRequest Plan() => new()
	{
		PlanInformation = new()
		{
			Name = Unique("plan"), Description = "live test plan",
			BillingPeriod = new() { Length = "1", Unit = "M" },
			BillingCycles = new() { Total = "12" }
		},
		OrderInformation = new() { AmountDetails = new() { BillingAmount = "10", Currency = CybersourceCurrencies.Gbp, SetupFee = "0" } }
	};

	private static async Task<string> NewCustomer()
	{
		var identifier = Ok(await Api.InstrumentIdentifiers.PostInstrumentIdentifierAsync(new PostInstrumentIdentifierRequest
		{
			Card = new InstrumentIdentifierCard { Number = "4111111111111111" }
		})).Id!;
		var customer = Ok(await Api.Customers.PostCustomerAsync(new PostCustomerRequest
		{
			ClientReferenceInformation = new CustomerClientReferenceInformation { Code = Unique("customer") }
		}));
		Ok(await Api.CustomerPaymentInstruments.PostCustomerPaymentInstrumentAsync(customer.Id!, new PostPaymentInstrumentRequest
		{
			Default = true,
			Card = new DefaultPaymentInstrumentCard { ExpirationMonth = "12", ExpirationYear = "2031" },
			BillTo = new DefaultPaymentInstrumentBillTo
			{
				FirstName = "Jane", LastName = "Doe", Address1 = "1 Market St", Locality = "London", PostalCode = "SW1A 1AA", Country = "GB",
				Email = "jane.doe@example.com"
			},
			InstrumentIdentifier = new DefaultPaymentInstrumentInstrumentIdentifier { Id = identifier }
		}));
		return customer.Id!;
	}

	[Test]
	public async Task Plan_IsCreatedChangedAndDeleted()
	{
		var plan = Ok(await Api.Plans.CreatePlanAsync(Plan()));
		Assert.That(plan.Id, Is.Not.Null);

		Assert.That(Ok(await Api.Plans.GetPlanAsync(plan.Id!)).Id, Is.EqualTo(plan.Id));
		Assert.That(Ok(await Api.Plans.GetPlansAsync()).Plans, Is.Not.Empty);
		Ok(await Api.Plans.UpdatePlanAsync(plan.Id!, new UpdatePlanRequest { PlanInformation = new() { Description = "changed" } }));
		Ok(await Api.Plans.DeactivatePlanAsync(plan.Id!));
		Ok(await Api.Plans.ActivatePlanAsync(plan.Id!));
		Ok(await Api.Plans.DeletePlanAsync(plan.Id!));
	}

	[Test]
	public async Task Subscription_IsCreatedSuspendedAndCancelled()
	{
		var plan = Ok(await Api.Plans.CreatePlanAsync(Plan()));
		var customer = await NewCustomer();

		var subscription = Ok(await Api.Subscriptions.CreateSubscriptionAsync(new CreateSubscriptionRequest
		{
			ClientReferenceInformation = new() { Code = Unique("subscription") },
			SubscriptionInformation = new() { PlanId = plan.Id, Name = Unique("name"), StartDate = DateTime.UtcNow.ToString("yyyy-MM-dd") },
			PaymentInformation = new() { Customer = new() { Id = customer } }
		}));
		try
		{
			Assert.That(subscription.Id, Is.Not.Null);
			Ok(await Api.Subscriptions.GetSubscriptionAsync(subscription.Id!));
			Assert.That(Ok(await Api.Subscriptions.GetAllSubscriptionsAsync()).Subscriptions, Is.Not.Empty);
			Ok(await Api.Subscriptions.SubscriptionsIdPaymentsGetAsync(subscription.Id!));
			Ok(await Api.Subscriptions.UpdateSubscriptionAsync(subscription.Id!, new UpdateSubscriptionRequest
			{
				SubscriptionInformation = new() { Name = Unique("renamed") }
			}));
			Ok(await Api.Subscriptions.SubscriptionsIdPaymentsPutAsync(subscription.Id!, new SubscriptionsIdPaymentsPutRequest { BillingCyclesToSkip = [2] }));
			Ok(await Api.Subscriptions.SuspendSubscriptionAsync(subscription.Id!));
			Ok(await Api.Subscriptions.ActivateSubscriptionAsync(subscription.Id!));
		}
		finally
		{
			await Api.Subscriptions.CancelSubscriptionAsync(subscription.Id!);
		}
	}
}
