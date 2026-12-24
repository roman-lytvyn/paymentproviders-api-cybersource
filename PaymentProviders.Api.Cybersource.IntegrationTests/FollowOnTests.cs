namespace PaymentProviders.Api.Cybersource.IntegrationTests;

/// <summary>Follow-on calls on a sale, and plans.</summary>
public class FollowOnTests : TestsBase
{
	private static CreatePaymentRequest Sale(string amount) => new()
	{
		ClientReferenceInformation = new ClientReferenceInformation { Code = Unique("order") },
		ProcessingInformation = new ProcessingInformation { Capture = true },
		PaymentInformation = new PaymentInformation
		{
			Card = new Card { Number = "4111111111111111", ExpirationMonth = "12", ExpirationYear = "2031" }
		},
		OrderInformation = new OrderInformation
		{
			AmountDetails = new AmountDetails { TotalAmount = amount, Currency = CybersourceCurrencies.Gbp },
			BillTo = new BillTo
			{
				FirstName = "Jane", LastName = "Doe", Address1 = "1 Market St", Locality = "London",
				PostalCode = "SW1A 1AA", Country = "GB", Email = "jane.doe@example.com"
			}
		}
	};

	private static RefundPaymentRequest Refund(string amount) => new()
	{
		ClientReferenceInformation = new RefundPaymentClientReferenceInformation { Code = Unique("refund") },
		OrderInformation = new RefundPaymentOrderInformation
		{
			AmountDetails = new CapturePaymentOrderInformationAmountDetails { TotalAmount = amount, Currency = CybersourceCurrencies.Gbp }
		}
	};

	private static VoidPaymentRequest Void() => new()
	{
		ClientReferenceInformation = new AuthReversalClientReferenceInformation { Code = Unique("void") }
	};

	[Test]
	public async Task Sale_IsRefunded()
	{
		var sale = Ok(await Api.Payments.CreatePaymentAsync(Sale("8.00")));

		var refund = Ok(await Api.Refunds.RefundPaymentAsync(sale.Id!, Refund("3.00")));
		Assert.That(refund.Status, Is.EqualTo(PaymentStatus.Pending));

		Ok(await Api.Voids.VoidRefundAsync(refund.Id!, Void()));
	}

	[Test]
	public async Task Capture_IsVoided()
	{
		var authorization = Sale("7.00");
		authorization.ProcessingInformation!.Capture = false;
		var payment = Ok(await Api.Payments.CreatePaymentAsync(authorization));
		var capture = Ok(await Api.Captures.CapturePaymentAsync(payment.Id!, new CapturePaymentRequest
		{
			ClientReferenceInformation = new ClientReferenceInformation { Code = Unique("capture") },
			OrderInformation = new CapturePaymentOrderInformation
			{
				AmountDetails = new CapturePaymentOrderInformationAmountDetails { TotalAmount = "7.00", Currency = CybersourceCurrencies.Gbp }
			}
		}));

		Ok(await Api.Voids.VoidCaptureAsync(capture.Id!, Void()));
	}

	[Test]
	public async Task Credit_IsVoided()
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
				AmountDetails = new CapturePaymentOrderInformationAmountDetails { TotalAmount = "1.00", Currency = CybersourceCurrencies.Gbp },
				BillTo = new CapturePaymentOrderInformationBillTo { FirstName = "Jane", LastName = "Doe", Address1 = "1 Market St", Locality = "London", PostalCode = "SW1A 1AA", Country = "GB", Email = "jane.doe@example.com" }
			}
		}));

		Ok(await Api.Voids.VoidCreditAsync(credit.Id!, Void()));
	}
}
