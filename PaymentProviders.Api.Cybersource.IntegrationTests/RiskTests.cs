namespace PaymentProviders.Api.Cybersource.IntegrationTests;

/// <summary>Address verification, export compliance, payer authentication and Decision Manager.</summary>
public class RiskTests : TestsBase
{
	private static string Email() => $"jane.doe{DateTime.UtcNow:yyMMddHHmmssfff}@example.com";

	[Test]
	public async Task CustomerAddress_IsVerified()
	{
		var result = Ok(await Api.Verifications.VerifyCustomerAddressAsync(new VerifyCustomerAddressRequest
		{
			ClientReferenceInformation = new() { Code = Unique("address") },
			OrderInformation = new()
			{
				BillTo = new() { Address1 = "1 Market St", Locality = "San Francisco", AdministrativeArea = "CA", PostalCode = "94105", Country = "US" }
			}
		}));
		Assert.That(result.Status, Is.Not.Null);
	}

	[Test]
	public async Task ExportCompliance_IsValidated()
	{
		var result = Ok(await Api.Verifications.ValidateExportComplianceAsync(new ValidateExportComplianceRequest
		{
			ClientReferenceInformation = new() { Code = Unique("export") },
			OrderInformation = new()
			{
				BillTo = new()
				{
					FirstName = "Jane", LastName = "Doe", Address1 = "1 Market St", Locality = "San Francisco",
					AdministrativeArea = "CA", PostalCode = "94105", Country = "US", Email = "jane.doe@example.com"
				}
			},
			DeviceInformation = new() { IpAddress = "203.0.113.10" }
		}));
		Assert.That(result.Status, Is.Not.Null);
	}

	[Test]
	public async Task PayerAuthentication_SetsUpChecksEnrollmentAndValidates()
	{
		var setup = Ok(await Api.PayerAuthentication.PayerAuthSetupAsync(new PayerAuthSetupRequest
		{
			ClientReferenceInformation = new() { Code = Unique("setup") },
			PaymentInformation = new() { Card = new() { Type = CardType.Visa, ExpirationMonth = "12", ExpirationYear = "2031", Number = "4000000000001091" } }
		}));
		Assert.That(setup.Status, Is.Not.Null);

		var enrollment = Ok(await Api.PayerAuthentication.CheckPayerAuthEnrollmentAsync(new CheckPayerAuthEnrollmentRequest
		{
			ClientReferenceInformation = new() { Code = Unique("enrollment") },
			PaymentInformation = new() { Card = new() { Type = CardType.Visa, ExpirationMonth = "12", ExpirationYear = "2031", Number = "4000000000001091" } },
			OrderInformation = new()
			{
				AmountDetails = new() { TotalAmount = "10.00", Currency = CybersourceCurrencies.Usd },
				BillTo = new()
				{
					FirstName = "Jane", LastName = "Doe", Address1 = "1 Market St", Locality = "San Francisco",
					AdministrativeArea = "CA", PostalCode = "94105", Country = "US", Email = "jane.doe@example.com"
				}
			},
			ConsumerAuthenticationInformation = new() { TransactionMode = "eCommerce" }
		}));
		var transactionId = enrollment.ConsumerAuthenticationInformation?.AuthenticationTransactionId;
		Assert.That(transactionId, Is.Not.Null.And.Not.Empty);

		var validation = Ok(await Api.PayerAuthentication.ValidateAuthenticationResultsAsync(new ValidateAuthenticationResultsRequest
		{
			ClientReferenceInformation = new() { Code = Unique("validation") },
			PaymentInformation = new() { Card = new() { Type = CardType.Visa, ExpirationMonth = "12", ExpirationYear = "2031", Number = "4000000000001091" } },
			OrderInformation = new() { AmountDetails = new() { TotalAmount = "10.00", Currency = CybersourceCurrencies.Usd } },
			ConsumerAuthenticationInformation = new() { AuthenticationTransactionId = transactionId }
		}));
		Assert.That(validation.Status, Is.Not.Null);
	}

	[Test]
	public async Task DecisionManager_ScreensCommentsAndMarks()
	{
		var decision = Ok(await Api.DecisionManager.CreateBundledDecisionManagerCaseAsync(new CreateBundledDecisionManagerCaseRequest
		{
			ClientReferenceInformation = new() { Code = Unique("decision") },
			PaymentInformation = new() { Card = new() { Type = CardType.Visa, ExpirationMonth = "12", ExpirationYear = "2031", Number = "4111111111111111" } },
			OrderInformation = new()
			{
				AmountDetails = new() { TotalAmount = "10.00", Currency = CybersourceCurrencies.Usd },
				BillTo = new()
				{
					FirstName = "Jane", LastName = "Doe", Address1 = "1 Market St", Locality = "San Francisco",
					AdministrativeArea = "CA", PostalCode = "94105", Country = "US", Email = "jane.doe@example.com"
				}
			}
		}));
		Assert.That(decision.Status, Is.Not.Null);

		Ok(await Api.DecisionManager.CommentDecisionManagerCaseAsync(decision.Id!, new CommentDecisionManagerCaseRequest { Comments = "checked" }));
		Ok(await Api.DecisionManager.FraudUpdateAsync(decision.Id!, new FraudUpdateRequest
		{
			RiskInformation = new() { MarkingDetails = new() { Action = "add", Reason = "suspected", Notes = "live test" } }
		}));
	}

	[TestCase("negative")]
	[TestCase("review")]
	public async Task ListEntry_IsAdded(string list)
	{
		Ok(await Api.DecisionManager.AddNegativeAsync(list, new AddNegativeRequest
		{
			ClientReferenceInformation = new() { Code = Unique("entry") },
			OrderInformation = new() { BillTo = new() { Email = Email() } },
			RiskInformation = new() { MarkingDetails = new() { Action = "add", Notes = "live test" } }
		}));
	}
}
