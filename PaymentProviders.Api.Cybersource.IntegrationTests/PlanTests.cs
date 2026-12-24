namespace PaymentProviders.Api.Cybersource.IntegrationTests;

/// <summary>Recurring billing plan and subscription codes.</summary>
public class PlanTests : TestsBase
{
	[Test]
	public async Task PlanCode_IsGenerated() => Ok(await Api.Plans.GetPlanCodeAsync());

	[Test]
	public async Task SubscriptionCode_IsGenerated() => Ok(await Api.Subscriptions.GetSubscriptionCodeAsync());
}
