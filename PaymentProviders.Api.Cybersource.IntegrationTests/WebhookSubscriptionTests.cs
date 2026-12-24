namespace PaymentProviders.Api.Cybersource.IntegrationTests;

/// <summary>
/// Webhook subscriptions of the Notification Subscriptions API. The sandbox account holds one subscription, the one
/// that delivers to the webhook inbox; it is read and updated with its own values, and is never created or deleted here.
/// </summary>
public class WebhookSubscriptionTests : TestsBase
{
	private static async Task<GetWebhookSubscriptionsByOrgResult> SubscriptionAsync() =>
		Ok(await Api.Webhooks.GetWebhookSubscriptionsByOrgAsync(CybersourceTestConfig.OrganizationId!)).First();

	[Test]
	public async Task Products_AreListed()
	{
		var products = Ok(await Api.WebhookSetup.FindProductsToSubscribeAsync(CybersourceTestConfig.OrganizationId!));
		Assert.That(products, Is.Not.Empty);
		Assert.That(products.SelectMany(product => product.EventTypes!), Is.Not.Empty);
	}

	[Test]
	public async Task Subscription_IsListedAndRead()
	{
		var listed = await SubscriptionAsync();
		var read = Ok(await Api.Webhooks.GetWebhookSubscriptionByIdAsync(listed.WebhookId!));
		Assert.That(read.WebhookId, Is.EqualTo(listed.WebhookId));
		Assert.That(read.Products, Is.Not.Empty);
	}

	[Test]
	public async Task Subscription_IsUpdatedWithItsOwnValues()
	{
		var current = await SubscriptionAsync();
		Ok(await Api.Webhooks.UpdateWebhookSubscriptionAsync(current.WebhookId!, new UpdateWebhookSubscriptionRequest
		{
			Name = current.Name,
			OrganizationId = current.OrganizationId,
			Description = current.Description,
			Products = current.Products,
			WebhookUrl = current.WebhookUrl,
			HealthCheckUrl = current.HealthCheckUrl,
			SecurityPolicy = current.SecurityPolicy
		}));
	}
}
