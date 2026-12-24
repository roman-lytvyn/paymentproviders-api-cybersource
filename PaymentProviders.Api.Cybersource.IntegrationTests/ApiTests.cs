namespace PaymentProviders.Api.Cybersource.IntegrationTests;

/// <summary>Payments and the token store against the sandbox. The sandbox account settles in pounds sterling.</summary>
public class ApiTests : TestsBase
{
	private const string Currency = CybersourceCurrencies.Gbp;

	private static CreatePaymentRequest Payment(bool capture, string amount = "10.00") => new()
	{
		ClientReferenceInformation = new ClientReferenceInformation { Code = Unique("order") },
		ProcessingInformation = new ProcessingInformation { Capture = capture },
		PaymentInformation = new PaymentInformation
		{
			Card = new Card { Number = "4111111111111111", ExpirationMonth = "12", ExpirationYear = "2031" }
		},
		OrderInformation = new OrderInformation
		{
			AmountDetails = new AmountDetails { TotalAmount = amount, Currency = Currency },
			BillTo = new BillTo
			{
				FirstName = "Jane", LastName = "Doe", Address1 = "1 Market St", Locality = "London",
				PostalCode = "SW1A 1AA", Country = "GB", Email = "jane.doe@example.com"
			}
		}
	};

	private static CapturePaymentOrderInformation Amount(string total) => new()
	{
		AmountDetails = new CapturePaymentOrderInformationAmountDetails { TotalAmount = total, Currency = Currency }
	};

	[Test]
	public async Task Payment_IsAuthorized_Captured_AndRefunded()
	{
		var payment = Ok(await Api.Payments.CreatePaymentAsync(Payment(capture: false)));
		Assert.That(payment.Status, Is.EqualTo(PaymentStatus.Authorized));

		var capture = Ok(await Api.Captures.CapturePaymentAsync(payment.Id!, new CapturePaymentRequest
		{
			ClientReferenceInformation = new ClientReferenceInformation { Code = Unique("capture") },
			OrderInformation = Amount("10.00")
		}));
		Assert.That(capture.Status, Is.EqualTo(PaymentStatus.Pending));

		var refund = Ok(await Api.Refunds.RefundCaptureAsync(capture.Id!, new RefundPaymentRequest
		{
			ClientReferenceInformation = new RefundPaymentClientReferenceInformation { Code = Unique("refund") },
			OrderInformation = new RefundPaymentOrderInformation { AmountDetails = Amount("4.00").AmountDetails }
		}));
		Assert.That(refund.Status, Is.EqualTo(PaymentStatus.Pending));
	}

	[Test]
	public async Task Authorization_IsReversed()
	{
		var payment = Ok(await Api.Payments.CreatePaymentAsync(Payment(capture: false, "5.00")));

		var reversal = Ok(await Api.Reversals.AuthReversalAsync(payment.Id!, new AuthReversalRequest
		{
			ClientReferenceInformation = new AuthReversalClientReferenceInformation { Code = Unique("reversal") },
			ReversalInformation = new ReversalInformation { AmountDetails = new ReversalInformationAmountDetails { TotalAmount = "5.00" }, Reason = "testing" }
		}));
		Assert.That(reversal.Status, Is.EqualTo("REVERSED"));
	}

	[Test]
	public async Task Sale_IsVoided()
	{
		var payment = Ok(await Api.Payments.CreatePaymentAsync(Payment(capture: true, "6.00")));
		Assert.That(payment.Status, Is.EqualTo(PaymentStatus.Authorized));

		var voided = Ok(await Api.Voids.VoidPaymentAsync(payment.Id!, new VoidPaymentRequest
		{
			ClientReferenceInformation = new AuthReversalClientReferenceInformation { Code = Unique("void") }
		}));
		Assert.That(voided.Status, Is.EqualTo("VOIDED"));
	}

	[Test]
	public async Task Payment_WithoutACard_IsRefused()
	{
		var request = Payment(capture: false);
		request.PaymentInformation = new PaymentInformation();

		Refused(await Api.Payments.CreatePaymentAsync(request));
	}

	[Test]
	public async Task Transaction_IsRead()
	{
		var payment = Ok(await Api.Payments.CreatePaymentAsync(Payment(capture: false, "3.00")));

		// The reporting store lags behind the payment for a short while.
		CybersourceResponse<GetTransactionResponse> response;
		var attempt = 0;
		do
		{
			await Task.Delay(TimeSpan.FromSeconds(5));
			response = await Api.TransactionDetails.GetTransactionAsync(payment.Id!);
		}
		while (!response.IsSuccess && ++attempt < 8);

		Assert.That(Ok(response).Id, Is.EqualTo(payment.Id));
	}

	[Test]
	public async Task InstrumentIdentifier_IsCreatedAndRead()
	{
		var created = Ok(await Api.InstrumentIdentifiers.PostInstrumentIdentifierAsync(new PostInstrumentIdentifierRequest
		{
			Card = new InstrumentIdentifierCard { Number = "4111111111111111" }
		}));
		Assert.That(created.State, Is.EqualTo("ACTIVE"));

		var read = Ok(await Api.InstrumentIdentifiers.GetInstrumentIdentifierAsync(created.Id!));
		Assert.That(read.Id, Is.EqualTo(created.Id));
	}

	[Test]
	public async Task Customer_IsCreatedChangedAndDeleted()
	{
		var created = Ok(await Api.Customers.PostCustomerAsync(new PostCustomerRequest
		{
			ClientReferenceInformation = new CustomerClientReferenceInformation { Code = Unique("customer") }
		}));
		Assert.That(created.Id, Is.Not.Null);

		Ok(await Api.Customers.GetCustomerAsync(created.Id!));
		Ok(await Api.Customers.DeleteCustomerAsync(created.Id!));
	}

	[Test]
	public async Task Plans_AreListed() => Ok(await Api.Plans.GetPlansAsync());

	[Test]
	public async Task Subscriptions_AreListed() => Ok(await Api.Subscriptions.GetAllSubscriptionsAsync());

	[Test]
	public async Task ReportDefinitions_AreListed() => Ok(await Api.ReportDefinitions.GetResourceV2InfoAsync());
}
