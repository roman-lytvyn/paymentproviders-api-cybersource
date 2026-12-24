namespace PaymentProviders.Api.Cybersource.IntegrationTests;

/// <summary>Reports and report subscriptions.</summary>
public class ReportingTests : TestsBase
{
	private static readonly List<string> Fields = ["Request.RequestID", "Request.TransactionDate", "Request.MerchantID", "PaymentData.PaymentRequestID"];

	[Test]
	public async Task Report_IsRequestedAndSearched()
	{
		var now = DateTime.UtcNow;
		var name = Unique("report");
		Ok(await Api.Reports.CreateReportAsync(new CreateReportRequest
		{
			OrganizationId = CybersourceTestConfig.OrganizationId,
			ReportDefinitionName = "TransactionRequestClass",
			ReportFields = Fields,
			ReportMimeType = "application/xml",
			ReportName = name,
			Timezone = "GMT",
			ReportStartTime = now.AddHours(-2).ToString("yyyy-MM-ddTHH:mm:ssZ"),
			ReportEndTime = now.AddHours(-1).ToString("yyyy-MM-ddTHH:mm:ssZ")
		}));

		var search = Ok(await Api.Reports.SearchReportsAsync(now.AddDays(-1).ToString("yyyy-MM-ddTHH:mm:ssZ"), now.AddMinutes(1).ToString("yyyy-MM-ddTHH:mm:ssZ"), "executedTime"));
		var found = search.ReportSearchResults!.Single(report => report.ReportName == name);
		Ok(await Api.Reports.GetReportByReportIdAsync(found.ReportId!));
	}

	[Test]
	public async Task ReportSubscription_IsCreatedReadAndDeleted()
	{
		var name = Unique("subscription");
		Ok(await Api.ReportSubscriptions.CreateSubscriptionAsync(new CreateSubscriptionRequest2
		{
			OrganizationId = CybersourceTestConfig.OrganizationId,
			ReportDefinitionName = "TransactionRequestClass",
			ReportFields = Fields,
			ReportMimeType = "application/xml",
			ReportFrequency = "DAILY",
			ReportName = name,
			Timezone = "GMT",
			StartTime = "0900",
			StartDay = 1
		}));
		try
		{
			Assert.That(Ok(await Api.ReportSubscriptions.GetSubscriptionAsync(name)).ReportName, Is.EqualTo(name));
			Assert.That(Ok(await Api.ReportSubscriptions.GetAllSubscriptionsAsync()).Embedded!.Subscriptions, Has.Some.Property("ReportName").EqualTo(name));
		}
		finally
		{
			Ok(await Api.ReportSubscriptions.DeleteSubscriptionAsync(name));
		}
	}

	[Test]
	public async Task StandardReportSubscription_IsCreatedAndDeleted()
	{
		Ok(await Api.ReportSubscriptions.CreateStandardOrClassicSubscriptionAsync(new CreateStandardOrClassicSubscriptionRequest
		{
			ReportDefinitionName = "TransactionRequestClass",
			SubscriptionType = "STANDARD",
			ReportName = "TransactionRequestReport",
			ReportMimeType = "application/xml",
			ReportFrequency = "DAILY",
			Timezone = "GMT",
			StartTime = "0900",
			StartDay = 1
		}));
		Ok(await Api.ReportSubscriptions.DeleteSubscriptionAsync("TransactionRequestReport"));
	}
}
