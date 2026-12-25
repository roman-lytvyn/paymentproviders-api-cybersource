# Cybersource API client for .NET

[![pipeline status](https://img.shields.io/gitlab/pipeline-status/payments%2Fapi%2Fcybersource?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/cybersource/-/pipelines)
[![coverage](https://img.shields.io/gitlab/pipeline-coverage/payments%2Fapi%2Fcybersource?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/cybersource/-/pipelines)
[![endpoints](https://img.shields.io/endpoint?url=https%3A%2F%2Fgit.lytvyn.org%2Fapi%2Fv4%2Fprojects%2Fpayments%252Fapi%252Fcybersource%2Fjobs%2Fartifacts%2Fmain%2Fraw%2FTestResults%2Fendpoints.json%3Fjob%3Dintegration-tests)
[![NuGet version](https://img.shields.io/nuget/v/PaymentProviders.Api.Cybersource)](https://www.nuget.org/packages/PaymentProviders.Api.Cybersource)
[![NuGet downloads](https://img.shields.io/nuget/dt/PaymentProviders.Api.Cybersource)](https://www.nuget.org/packages/PaymentProviders.Api.Cybersource)
[![license: MIT](https://img.shields.io/badge/license-MIT-blue)](https://git.lytvyn.org/payments/api/cybersource/-/blob/main/LICENSE)

A typed client for the [Cybersource REST API](https://developer.cybersource.com/api-reference-assets/index.html):
payments, captures, refunds, voids, reversals, credits, the token store (customers, payment instruments, instrument
identifiers, shipping addresses), transaction search and details, recurring billing, reporting, risk services and
webhook subscriptions.

- **Your keys only.** Give it the organization ID, the key ID and the shared secret; requests are signed for you.
- **No exceptions for API errors.** Every call returns a response that holds either the result or Cybersource's error.
- **Runs almost anywhere.** Targets `netstandard2.0` and `net10.0`.

## Installation

```shell
dotnet add package PaymentProviders.Api.Cybersource
```

## Quick start

1. [Create a sandbox account](https://developer.cybersource.com/hello-world/sandbox.html). Production uses a merchant
   account from your Cybersource contact.
2. Sign in to the [test Business Center](https://ebctest.cybersource.com/) (production:
   [Business Center](https://ebc2.cybersource.com/)). The organization ID is the merchant ID shown at the top of the page.
3. Open Payment Configuration > Key Management, choose Generate key > REST - Shared Secret, then download the key
   ([step by step](https://developer.cybersource.com/docs/cybs/en-us/security-keys/user/all/ada/security-keys/keys-manage/keys-rest-intro/restgs-security-key-pair-task.html)).
   The file holds the key ID and the shared secret. Test and production need separate keys.
4. Take a payment:

```csharp
using PaymentProviders.Api.Cybersource;
using PaymentProviders.Api.Cybersource.Models;

var cybersource = CybersourceApiClient.Create(organizationId, keyId, sharedSecret);

var payment = await cybersource.Payments.CreatePaymentAsync(new CreatePaymentRequest
{
    ProcessingInformation = new ProcessingInformation { Capture = true },
    PaymentInformation = new PaymentInformation
    {
        Card = new Card { Number = "4111111111111111", ExpirationMonth = "12", ExpirationYear = "2031" }
    },
    OrderInformation = new OrderInformation
    {
        AmountDetails = new AmountDetails { TotalAmount = "10.00", Currency = CybersourceCurrencies.Gbp },
        BillTo = new BillTo
        {
            FirstName = "Jane", LastName = "Doe", Address1 = "1 Market St", Locality = "London",
            PostalCode = "SW1A 1AA", Country = "GB", Email = "jane.doe@example.com"
        }
    }
});

if (payment.IsSuccess)
    Console.WriteLine($"{payment.Value!.Id} {payment.Value.Status}");
```

Fixed values are available as constants: `PaymentStatus`, `CardType`, `CommerceIndicator`, `WebhookSecurityType` and
`CybersourceCurrencies`. A sandbox merchant accepts only the currencies of its processor setup, which is often a single one.

The client uses the sandbox (`apitest.cybersource.com`) unless you ask for production:

```csharp
var live = CybersourceApiClient.Create(organizationId, keyId, sharedSecret, CybersourceEnvironment.Live);
```

## Common tasks

Amounts are strings with the decimal point, as Cybersource expects: `"10.00"`.

### Authorize now, capture later

```csharp
var authorization = await cybersource.Payments.CreatePaymentAsync(request);   // ProcessingInformation.Capture = false

var capture = await cybersource.Captures.CapturePaymentAsync(authorization.Value!.Id!, new CapturePaymentRequest
{
    OrderInformation = new CapturePaymentOrderInformation
    {
        AmountDetails = new CapturePaymentOrderInformationAmountDetails { TotalAmount = "10.00", Currency = CybersourceCurrencies.Gbp }
    }
});
```

### Refund or void

```csharp
var refund = await cybersource.Refunds.RefundCaptureAsync(captureId, new RefundPaymentRequest
{
    OrderInformation = new RefundPaymentOrderInformation
    {
        AmountDetails = new CapturePaymentOrderInformationAmountDetails { TotalAmount = "4.00", Currency = CybersourceCurrencies.Gbp }
    }
});

var voided = await cybersource.Voids.VoidCaptureAsync(captureId, new VoidPaymentRequest());
```

### Store a customer

```csharp
var customer = await cybersource.Customers.PostCustomerAsync(new PostCustomerRequest
{
    ClientReferenceInformation = new CustomerClientReferenceInformation { Code = "customer-1" }
});

Console.WriteLine(customer.Value!.Id);
```

### Read a transaction

Transaction details appear a few seconds after the payment:

```csharp
var transaction = await cybersource.TransactionDetails.GetTransactionAsync(paymentId);
```

## Handling responses

Calls return `CybersourceResponse<T>`, or `CybersourceResponse` when Cybersource answers without a body.

| Member | Meaning |
|---|---|
| `IsSuccess` | `true` when Cybersource accepted the request |
| `StatusCode` | HTTP status code of the answer |
| `Value` | the answer, `null` when the call failed |
| `Error` | what Cybersource reported (`Status`, `Reason`, `Message`, `Details`), `null` when the call succeeded |
| `CorrelationId`, `RequestId` | quote them when you ask Cybersource about a call |
| `ETag` | the version of what the call read, for `IfMatch` in a later change |

```csharp
var response = await cybersource.Payments.CreatePaymentAsync(request);

if (!response.IsSuccess)
    Console.WriteLine($"{response.StatusCode}: {response.Error!.Reason} {response.Error.Message}");
```

## Webhooks

`cybersource.WebhookSetup` lists the products and events a merchant can subscribe to, and `cybersource.Webhooks` reads,
changes and tests subscriptions. An account can hold one subscription, which Cybersource reviews before it delivers.

Save a shared key for the subscription (`cybersource.WebhookSetup.SaveSymEgressKeyAsync`), keep it, and check the
`v-c-signature` header against the **raw** request body before trusting a notification:

```csharp
using PaymentProviders.Api.Cybersource.Webhooks;

var verifier = new CybersourceWebhookVerifier(sharedKey);

app.MapPost("/cybersource/events", async (HttpRequest request) =>
{
    var body = await new StreamReader(request.Body).ReadToEndAsync();

    if (!verifier.Verify(request.Headers["v-c-signature"], body))
        return Results.BadRequest();

    var notification = CybersourceWebhookVerifier.Parse(body);
    // notification.EventType, then notification.Payment, notification.Test or notification.Other

    return Results.Ok();
});
```

Webhook delivery could not be tested live: in the Barclaycard-hosted sandbox account the webhook subscription is active and
the test notification call succeeds, but no notification ever reaches the subscribed address. The account also offers no
shared-key option for delivery security, so the signature check follows the documented `v-c-signature` scheme and has not
been verified against a real delivery. The structure of the notification body was taken from the response of the test
notification call.

## Cancellation and client settings

Every call takes an optional `CancellationToken`. The request timeout is a setting, and the third constructor argument
takes your own `HttpMessageHandler`, for example for a proxy:

```csharp
var cybersource = new CybersourceApiClient(new CybersourceApiSettings
{
    OrganizationId = organizationId,
    KeyId = keyId,
    SharedSecret = sharedSecret,
    Environment = CybersourceEnvironment.Live,
    Timeout = TimeSpan.FromSeconds(30)
}, innerHandler: new HttpClientHandler { Proxy = proxy });
```

## Integration tests

The integration tests call the sandbox with the keys of a sandbox account. Set `CYBERSOURCE_ORGANIZATION_ID`,
`CYBERSOURCE_KEY_ID` and `CYBERSOURCE_SHARED_SECRET`; the optional `WEBHOOK_INBOX_URL` and `WEBHOOK_INBOX_TOKEN` name a
webhook inbox. Without keys the tests are skipped. After a run, `endpoints.txt` lists every endpoint with its result or
the reason the sandbox account cannot exercise it (`SandboxLimits.cs`).
