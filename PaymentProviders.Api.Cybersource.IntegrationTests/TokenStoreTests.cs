namespace PaymentProviders.Api.Cybersource.IntegrationTests;

/// <summary>Customers, payment instruments, shipping addresses and plans of the token store.</summary>
public class TokenStoreTests : TestsBase
{
	private static async Task<string> NewInstrumentIdentifier() =>
		Ok(await Api.InstrumentIdentifiers.PostInstrumentIdentifierAsync(new PostInstrumentIdentifierRequest
		{
			Card = new InstrumentIdentifierCard { Number = "4111111111111111" }
		})).Id!;

	private static PostPaymentInstrumentRequest Instrument(string identifier) => new()
	{
		Card = new DefaultPaymentInstrumentCard { ExpirationMonth = "12", ExpirationYear = "2031" },
		BillTo = new DefaultPaymentInstrumentBillTo
		{
			FirstName = "Jane", LastName = "Doe", Address1 = "1 Market St", Locality = "London", PostalCode = "SW1A 1AA", Country = "GB",
			Email = "jane.doe@example.com"
		},
		InstrumentIdentifier = new DefaultPaymentInstrumentInstrumentIdentifier { Id = identifier }
	};

	[Test]
	public async Task PaymentInstrument_IsCreatedChangedAndDeleted()
	{
		var created = Ok(await Api.PaymentInstruments.PostPaymentInstrumentAsync(Instrument(await NewInstrumentIdentifier())));
		Assert.That(created.Id, Is.Not.Null);

		Assert.That(Ok(await Api.PaymentInstruments.GetPaymentInstrumentAsync(created.Id!)).Id, Is.EqualTo(created.Id));

		var change = new PostPaymentInstrumentRequest
		{
			BillTo = new DefaultPaymentInstrumentBillTo { FirstName = "June", LastName = "Doe", Country = "GB", PostalCode = "SW1A 1AA", Address1 = "2 Market St", Locality = "London" }
		};
		Ok(await Api.PaymentInstruments.PatchPaymentInstrumentAsync(created.Id!, change));
		Ok(await Api.PaymentInstruments.DeletePaymentInstrumentAsync(created.Id!));
	}

	[Test]
	public async Task Customer_HoldsPaymentInstrumentsAndShippingAddresses()
	{
		var customer = Ok(await Api.Customers.PostCustomerAsync(new PostCustomerRequest
		{
			ClientReferenceInformation = new CustomerClientReferenceInformation { Code = Unique("customer") }
		}));
		try
		{
			var instrument = Ok(await Api.CustomerPaymentInstruments.PostCustomerPaymentInstrumentAsync(customer.Id!, Instrument(await NewInstrumentIdentifier())));
			Ok(await Api.CustomerPaymentInstruments.GetCustomerPaymentInstrumentsListAsync(customer.Id!));
			Ok(await Api.CustomerPaymentInstruments.GetCustomerPaymentInstrumentAsync(customer.Id!, instrument.Id!));
			Ok(await Api.CustomerPaymentInstruments.PatchCustomersPaymentInstrumentAsync(customer.Id!, instrument.Id!, new PostPaymentInstrumentRequest
			{
				BillTo = new DefaultPaymentInstrumentBillTo { FirstName = "June" }
			}));

			var address = Ok(await Api.CustomerShippingAddresses.PostCustomerShippingAddressAsync(customer.Id!, new PostCustomerShippingAddressRequest
			{
				ShipTo = new DefaultShippingAddressShipTo { FirstName = "Jane", LastName = "Doe", Address1 = "1 Market St", Locality = "London", PostalCode = "SW1A 1AA", Country = "GB" }
			}));
			Ok(await Api.CustomerShippingAddresses.GetCustomerShippingAddressesListAsync(customer.Id!));
			Ok(await Api.CustomerShippingAddresses.GetCustomerShippingAddressAsync(customer.Id!, address.Id!));
			Ok(await Api.CustomerShippingAddresses.PatchCustomersShippingAddressAsync(customer.Id!, address.Id!, new PostCustomerShippingAddressRequest
			{
				ShipTo = new DefaultShippingAddressShipTo { FirstName = "June" }
			}));
			Ok(await Api.CustomerShippingAddresses.DeleteCustomerShippingAddressAsync(customer.Id!, address.Id!));
			Ok(await Api.CustomerPaymentInstruments.DeleteCustomerPaymentInstrumentAsync(customer.Id!, instrument.Id!));
		}
		finally
		{
			await Api.Customers.DeleteCustomerAsync(customer.Id!);
		}
	}

	[Test]
	public async Task Customer_IsChanged()
	{
		var customer = Ok(await Api.Customers.PostCustomerAsync(new PostCustomerRequest
		{
			ClientReferenceInformation = new CustomerClientReferenceInformation { Code = Unique("customer") }
		}));
		try
		{
			Ok(await Api.Customers.PatchCustomerAsync(customer.Id!, new PostCustomerRequest
			{
				ClientReferenceInformation = new CustomerClientReferenceInformation { Code = Unique("changed") }
			}));
		}
		finally
		{
			await Api.Customers.DeleteCustomerAsync(customer.Id!);
		}
	}

	[Test]
	public async Task InstrumentIdentifier_ListsItsPaymentInstruments()
	{
		var identifier = await NewInstrumentIdentifier();
		Ok(await Api.InstrumentIdentifiers.GetInstrumentIdentifierPaymentInstrumentsListAsync(identifier));
	}

	[Test]
	public async Task InstrumentIdentifier_IsDeleted()
	{
		var identifier = Ok(await Api.InstrumentIdentifiers.PostInstrumentIdentifierAsync(new PostInstrumentIdentifierRequest
		{
			Card = new InstrumentIdentifierCard { Number = "5555555555554444" }
		}));
		Ok(await Api.InstrumentIdentifiers.DeleteInstrumentIdentifierAsync(identifier.Id!));
	}

	[Test]
	public async Task Credit_IsPaidOut()
	{
		var credit = Ok(await Api.Credits.CreateCreditAsync(new CreateCreditRequest
		{
			ClientReferenceInformation = new ClientReferenceInformation { Code = Unique("credit") },
			PaymentInformation = new RefundPaymentPaymentInformation
			{
				Card = new RefundPaymentPaymentInformationCard { Number = "4111111111111111", ExpirationMonth = "12", ExpirationYear = "2031" }
			},
			OrderInformation = new RefundPaymentOrderInformation
			{
				AmountDetails = new CapturePaymentOrderInformationAmountDetails { TotalAmount = "2.00", Currency = CybersourceCurrencies.Gbp },
				BillTo = new CapturePaymentOrderInformationBillTo { FirstName = "Jane", LastName = "Doe", Address1 = "1 Market St", Locality = "London", PostalCode = "SW1A 1AA", Country = "GB", Email = "jane.doe@example.com" }
			}
		}));
		Assert.That(credit.Status, Is.EqualTo(PaymentStatus.Pending));
	}

	[Test]
	public async Task Transactions_AreSearched()
	{
		var search = Ok(await Api.TransactionSearch.CreateSearchAsync(new CreateSearchRequest
		{
			Save = false,
			Query = "submitTimeUtc:[NOW/DAY-1DAY TO NOW/DAY+1DAY}",
			Timezone = "UTC",
			Limit = 5,
			Offset = 0,
			Sort = "id:asc, submitTimeUtc:asc"
		}));
		Assert.That(search.SearchId, Is.Not.Null);
	}

	[Test]
	public async Task SavedSearch_IsRead()
	{
		var search = Ok(await Api.TransactionSearch.CreateSearchAsync(new CreateSearchRequest
		{
			Save = true,
			Name = Unique("search").Replace("-", ""),
			Query = "submitTimeUtc:[NOW/DAY-1DAY TO NOW/DAY+1DAY}",
			Timezone = "UTC",
			Limit = 5,
			Offset = 0,
			Sort = "id:asc, submitTimeUtc:asc"
		}));

		Ok(await Api.TransactionSearch.GetSearchAsync(search.SearchId!));
	}

	[Test]
	public async Task PaymentToken_IsRetrieved() =>
		Ok(await Api.PaymentTokens.RetrieveOrDeletePaymentTokenAsync(new RetrieveOrDeletePaymentTokenRequest
		{
			ProcessingInformation = new() { ActionList = ["RETRIEVE"] },
			PaymentInformation = new() { TokenizedPaymentMethod = new() { Id = await NewInstrumentIdentifier() } }
		}));

	[Test]
	public async Task ReportDefinition_IsRead() =>
		Ok(await Api.ReportDefinitions.GetResourceInfoByReportDefinitionAsync("TransactionRequestClass"));
}
