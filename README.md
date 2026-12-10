<!-- BEGIN GENERATED:logo -->
<div align="center">

<img src=".github/inbox-logo.png" alt="Elastic Email Inbox" width="96" />
<!-- END GENERATED:logo -->

# Elastic Email Inbox C# SDK

<!-- BEGIN GENERATED:header -->
Work with [Elastic Email Inbox](https://elasticemail.com/inbox) from C# and .NET. Read and answer customer conversations, assign them to teammates, and get notified when new messages arrive.

[![NuGet](https://img.shields.io/nuget/v/ElasticEmail.Inbox?logo=nuget&label=NuGet&color=004880)](https://www.nuget.org/packages/ElasticEmail.Inbox)
[![NuGet downloads](https://img.shields.io/nuget/dt/ElasticEmail.Inbox?logo=nuget&label=downloads&color=004880)](https://www.nuget.org/packages/ElasticEmail.Inbox)
[![.NET Standard](https://img.shields.io/badge/.NET%20Standard-2.0-512BD4?logo=dotnet)](https://learn.microsoft.com/dotnet/standard/net-standard)
[![API](https://img.shields.io/badge/API-v1-0A7BBB)](https://api.inbox.elasticemail.com/v1/openapi.json)
[![OpenAPI](https://img.shields.io/badge/OpenAPI-3.1-6BA539?logo=openapiinitiative&logoColor=white)](https://api.inbox.elasticemail.com/v1/openapi.json)
[![OpenAPI Generator](https://img.shields.io/badge/generated%20by-OpenAPI%20Generator-6BA539?logo=openapiinitiative&logoColor=white)](https://openapi-generator.tech)
[![MCP](https://img.shields.io/badge/MCP-compatible-5A45FF)](https://github.com/ElasticEmail/elasticemail-inbox-mcp)
[![License: MIT](https://img.shields.io/github/license/ElasticEmail/elasticemail-inbox-csharp?color=yellow)](LICENSE)

[![Latest release](https://img.shields.io/github/v/release/ElasticEmail/elasticemail-inbox-csharp?logo=github&label=release)](https://github.com/ElasticEmail/elasticemail-inbox-csharp/releases)
[![Last commit](https://img.shields.io/github/last-commit/ElasticEmail/elasticemail-inbox-csharp?logo=github)](https://github.com/ElasticEmail/elasticemail-inbox-csharp/commits/master)
[![Open issues](https://img.shields.io/github/issues/ElasticEmail/elasticemail-inbox-csharp?logo=github)](https://github.com/ElasticEmail/elasticemail-inbox-csharp/issues)
[![GitHub stars](https://img.shields.io/github/stars/ElasticEmail/elasticemail-inbox-csharp?style=flat&logo=github)](https://github.com/ElasticEmail/elasticemail-inbox-csharp/stargazers)

[What it does](#what-it-does) •
[Installation](#installation) •
[Quick start](#quick-start) •
[Examples](#more-examples) •
[Webhooks](#webhooks) •
[API reference](#api-reference) •
[Models](#models) •
[Contributing](#contributing)

</div>

---
<!-- END GENERATED:header -->

<p align="center">
  <img src=".github/quickstart.gif" alt="Listing open conversations and sending an email with the Elastic Email Inbox C# SDK" width="820" />
</p>

## What it does

Elastic Email Inbox is a shared inbox for teams. Email sent to addresses like support@ or sales@ arrives in one place together with live chat and SMS, and the team assigns each conversation, replies to it and leaves notes for each other.

This library lets your own software do that work without anyone opening the Inbox app. It could send a first reply when a customer writes in at night, open a ticket in your own system for every new message, close conversations nobody has touched in a month, or keep a screen in the office showing how many customers are waiting.

You'll need an API key, which an Inbox admin creates in settings, and someone comfortable writing C#. If you'd rather have an AI assistant such as Claude do this work, see [Use with AI agents](#use-with-ai-agents). That route needs no programming.

## What you can do

You can list conversations, open one with all of its messages and attachments, assign it to a teammate, snooze it until later or close it. One request can change up to 100 conversations at once.

You can send a new email, reply inside a conversation, forward a message, or add an internal note that only your team sees. Messages can carry tags.

Search looks through the subject and text of every message. You can narrow the results by inbox, status, assignee, tag or date.

Inbox can tell your software when something happens, such as a new message, a send that failed, or a conversation assigned to someone. It posts these to a web address you choose (a webhook). Software that can't receive calls from the internet can fetch the list of recent events instead. If your server was down, Inbox can send the missed webhooks again, and your program can save a bookmark in the event list so it picks up where it stopped.

Setup is covered too: creating inboxes, connecting your own email domain, and checking that the domain's DNS records are right.

### For C# developers

Every operation has a blocking method and an `…Async` method that takes a `CancellationToken`. The `…WithHttpInfo` variants also return the status code and response headers. Models are classes serialised with Newtonsoft.Json. For an event, `Event.ActualInstance` is the specific type, such as `MessageReceivedEvent`, and `GetMessageReceivedEvent()` returns it typed.

Sending methods take an `idempotencyKey`: if a send times out and you retry with the same key, the email still goes out only once. `ElasticEmail.Inbox.Client.Webhooks.Verify` checks that a webhook really came from Inbox.

## How it works

<p align="center">
  <img src=".github/how-it-works.svg" alt="Your app calls the REST API through this SDK, AI agents call the same operations over MCP, and Inbox sends signed events to your webhook endpoint" width="900" />
</p>

Your program talks to Inbox through this library, using an API key. AI assistants such as Claude can do the same things through the Inbox MCP server, also with an API key. When something happens in an inbox, Inbox can send the news straight to your server as a webhook, or your program can collect it from the event list when it's ready. Each webhook is signed, so your server can check it really came from Inbox.

## Requirements

| Platform | Version |
| --- | --- |
| .NET / .NET Core | 2.0 or later (library targets `netstandard2.0`) |
| .NET Framework | 4.6.1 or later |
| Mono / Xamarin | Any version that supports .NET Standard 2.0 |

You'll also need an Elastic Email Inbox **API key** (`cdk_live_…`). An organization admin creates one in [Settings → API keys](https://inbox.elasticemail.com/dashboard/settings/apikeys) and picks its scopes there. The key is shown once.

## Installation

Install [`ElasticEmail.Inbox`](https://www.nuget.org/packages/ElasticEmail.Inbox) from NuGet:

<!-- BEGIN GENERATED:install -->
```xml
<PackageReference Include="ElasticEmail.Inbox" Version="1.0.0" />
```
<!-- END GENERATED:install -->

Or with the .NET CLI:

```bash
dotnet add package ElasticEmail.Inbox
```

The package targets .NET Standard 2.0 and brings RestSharp, Newtonsoft.Json and Polly with it. The namespaces are:

```csharp
using ElasticEmail.Inbox.Api;     // InboxesApi, ConversationsApi, MessagesApi, …
using ElasticEmail.Inbox.Client;  // Configuration, ApiException, Webhooks
using ElasticEmail.Inbox.Model;   // request, response and event models
```

## Quick start

### Configure the client

```csharp
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

var config = new Configuration
{
    AccessToken = Environment.GetEnvironmentVariable("INBOX_API_KEY"),
};
```

The client talks to `https://api.inbox.elasticemail.com/v1` unless you set `BasePath`.

> [!TIP]
> Keep the key out of source code. Load it from an environment variable, user secrets or a secrets manager.

### List your inboxes

```csharp
var inboxes = await new InboxesApi(config).ListInboxesAsync();
foreach (var inbox in inboxes.Data)
{
    Console.WriteLine($"{inbox.Id} {inbox.EmailAddress}");
}
```

### Send an email

```csharp
var messages = new MessagesApi(config);
var sent = await messages.SendEmailAsync(
    Environment.GetEnvironmentVariable("INBOX_ID"),
    new SendEmailRequest(
        to: new List<string> { "jane@example.com" },
        subject: "Your order has shipped",
        text: "Hi Jane, order A-1042 is on its way."),
    idempotencyKey: Guid.NewGuid().ToString());
Console.WriteLine($"{sent.Data.Id} {sent.Data.ConversationId}");
```

The inbox sends from its own address. A custom domain has to be [verified](https://inbox.elasticemail.com/dashboard/settings/domains) before its inboxes can send.

### Reply to the latest open conversation

```csharp
var conversations = new ConversationsApi(config);
var messages = new MessagesApi(config);

var latest = (await conversations.ListConversationsAsync(status: "open", limit: 1)).Data;
if (latest.Count > 0)
{
    var thread = (await messages.ListConversationMessagesAsync(latest[0].Id, limit: 100)).Data;
    await messages.ReplyToMessageAsync(
        thread[thread.Count - 1].Id,
        replyToMessageRequest: new ReplyToMessageRequest(text: "Thanks, we're on it."));
}
```

### Timeouts, retries and a proxy

```csharp
using System.Net;
using Polly;
using RestSharp;

config.Timeout = TimeSpan.FromSeconds(30);  // per request, 100 seconds by default
config.Proxy = new WebProxy("http://proxy.example.com:8080");

// The client doesn't retry on its own. A Polly policy here applies to every API class.
RetryConfiguration.AsyncRetryPolicy = Policy
    .HandleResult<RestResponse>(r => (int)r.StatusCode == 429 || (int)r.StatusCode == 503)
    .WaitAndRetryAsync(3, attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt)));
```

`RetryPolicy` is the same for the blocking methods. The policy retries `POST`s too, so give sends an `idempotencyKey`.

## More examples

Twelve runnable examples are in [`examples/`](examples/README.md). Each one is a single-file .NET app that reads its inputs from environment variables, and each has a walkthrough next to it.

Function | Guide
------------ | -------------
[addDomain](examples/functions/addDomain.cs) | [readme](examples/functions/addDomain.md)
[bulkUpdateConversations](examples/functions/bulkUpdateConversations.cs) | [readme](examples/functions/bulkUpdateConversations.md)
[createWebhook](examples/functions/createWebhook.cs) | [readme](examples/functions/createWebhook.md)
[followEvents](examples/functions/followEvents.cs) | [readme](examples/functions/followEvents.md)
[handleErrors](examples/functions/handleErrors.cs) | [readme](examples/functions/handleErrors.md)
[listInboxes](examples/functions/listInboxes.cs) | [readme](examples/functions/listInboxes.md)
[listOpenConversations](examples/functions/listOpenConversations.cs) | [readme](examples/functions/listOpenConversations.md)
[readConversation](examples/functions/readConversation.cs) | [readme](examples/functions/readConversation.md)
[replyAndAddNote](examples/functions/replyAndAddNote.cs) | [readme](examples/functions/replyAndAddNote.md)
[searchMessages](examples/functions/searchMessages.cs) | [readme](examples/functions/searchMessages.md)
[sendEmail](examples/functions/sendEmail.cs) | [readme](examples/functions/sendEmail.md)
[verifyWebhook](examples/functions/verifyWebhook.cs) | [readme](examples/functions/verifyWebhook.md)

## Authentication

Every request sends the key as a bearer token: `Authorization: Bearer cdk_live_…`. The key belongs to the organization, and its scopes decide what it can call. A call outside them fails with `403 scope_missing`, and the problem body names the scope you need. Scopes can't be added to an existing key, so create a new one.

| Scope | Lets the key |
| --- | --- |
| `inboxes:read`, `inboxes:write` | list and read inboxes; create, rename and delete them |
| `conversations:read`, `conversations:write` | list and read conversations and their messages; assign, tag and change status |
| `messages:read` | read single messages, attachments and full-text search |
| `messages:send` | send new emails and forwards |
| `messages:write` | reply in a thread, add internal notes, set message tags |
| `webhooks:read`, `webhooks:write` | list webhook endpoints and deliveries; create, change, test and delete them |
| `events:subscribe` | read the event feed and keep checkpoints |
| `domains:read`, `domains:write` | list custom domains and their DNS records; add, verify and delete them |

A key can also be limited to some inboxes. Then it only sees conversations and messages in those inboxes, and an id from any other inbox answers `404`, the same as an id that doesn't exist.

## Errors and retries

Errors are [RFC 9457](https://www.rfc-editor.org/rfc/rfc9457) `application/problem+json` bodies. Branch on `code`, which is stable, not on `title` or `detail`. `remedies` says what to do next in plain words, and `request_id` is what support asks for.

```json
{
  "type": "urn:inbox:problem:scope_missing",
  "title": "API key lacks the required scope",
  "status": 403,
  "code": "scope_missing",
  "required_scope": "inboxes:read",
  "remedies": [
    {
      "summary": "Generate a new API key with the inboxes:read scope in Settings → API keys. Scopes cannot be added to an existing key.",
      "required_scope": "inboxes:read"
    }
  ],
  "request_id": "req_7f9c2b6e-3a1d-4c55-9d0e-2f6b1a8c4e11"
}
```

- `429 rate_limited` and `503` carry a `Retry-After` header in seconds. Wait that long, then retry.
- Sends, replies, forwards, notes and every other `POST` that creates something accept an `Idempotency-Key` header (1 to 128 of `A-Z a-z 0-9 _ -`). Retry with the same key and the same body within 24 hours and you get the first response back with `Idempotent-Replay: true`, and nothing is sent twice. The same key with a different body is `409 idempotency_key_reused`.
- A `409 idempotency_outcome_unknown` means the first attempt may have written something. Don't retry it blindly: look up the conversation first.

A failed call throws `ElasticEmail.Inbox.Client.ApiException`. `ErrorCode` is the HTTP status, `Headers` the response headers and `ErrorContent` the problem JSON as a string:

```csharp
using Newtonsoft.Json.Linq;

var inboxes = new InboxesApi(config);
try
{
    await inboxes.ListInboxesAsync();
}
catch (ApiException e)
{
    var problem = JObject.Parse(e.ErrorContent as string ?? "{}");
    if ((string)problem["code"] == "rate_limited")
    {
        var retryAfter = e.Headers
            .FirstOrDefault(h => string.Equals(h.Key, "Retry-After", StringComparison.OrdinalIgnoreCase))
            .Value?.FirstOrDefault();
        await Task.Delay(TimeSpan.FromSeconds(int.TryParse(retryAfter, out var s) ? s : 1));
    }
    else
    {
        Console.WriteLine($"{problem["code"]} {problem["request_id"]}");
    }
}
```

`Headers` keeps header names as the server sent them, so look them up without case.

## Pagination

List calls take `limit` (up to 100) and `cursor`, and answer `{ data, next_cursor, has_more }`. Pass `next_cursor` back as `cursor` until `has_more` is `false`. Cursors are opaque: don't build or edit them.

```csharp
var conversations = new ConversationsApi(config);
string cursor = null;
while (true)
{
    var page = await conversations.ListConversationsAsync(status: "open", limit: 100, cursor: cursor);
    foreach (var conversation in page.Data)
    {
        Console.WriteLine($"{conversation.Id} {conversation.Subject}");
    }
    if (!page.HasMore)
    {
        break;
    }
    cursor = page.NextCursor;
}
```

The event feed is the exception: pass `NextCursor` back as `after`, not `cursor`.

## Webhooks

Webhook endpoints receive events as signed JSON `POST` requests: `message.received`, `message.sent`, `message.failed`, `message.opened`, `message.spam`, `conversation.status_changed`, `conversation.assigned` and `domain.verified`. The endpoint must be `https` and answer `2xx` within 10 seconds. Failed deliveries are retried 7 more times over about 24 hours.

Each request has Standard Webhooks headers: `webhook-id`, `webhook-timestamp` and `webhook-signature`. The signature is `base64(HMAC-SHA256(key, "{webhook-id}.{webhook-timestamp}.{raw body}"))`, where the key is the base64-decoded secret without its `whsec_` prefix. Check it against the raw body before you parse it, reject timestamps more than 5 minutes off, and use `webhook-id` to drop duplicates. During a secret rotation the header holds two signatures separated by a space, and either one is valid.

The secret is returned once, when you create the endpoint or rotate its secret.

The SDK includes a verifier, `ElasticEmail.Inbox.Client.Webhooks.Verify`. Give it the secret, the request headers and the raw body:

```csharp
using System.Text;
using ElasticEmail.Inbox.Client;

// ASP.NET Core minimal API
app.MapPost("/hooks/inbox", async (HttpRequest request) =>
{
    using var buffer = new MemoryStream();
    await request.Body.CopyToAsync(buffer);
    var rawBody = buffer.ToArray();

    if (!Webhooks.Verify(Environment.GetEnvironmentVariable("INBOX_WEBHOOK_SECRET"), request.Headers, rawBody))
    {
        return Results.StatusCode(401);
    }
    var ev = ElasticEmail.Inbox.Model.Event.FromJson(Encoding.UTF8.GetString(rawBody));
    // dedupe on the event id, then handle the event type
    return Results.NoContent();
});
```

`headers` can be `Request.Headers`, any `IEnumerable<KeyValuePair<string, TValue>>` such as a `Dictionary<string, string>`, or a `NameValueCollection` (`HttpListenerRequest.Headers`). Another overload takes the `webhook-id`, `webhook-timestamp` and `webhook-signature` values one by one.

`Event.FromJson` gives a typed event: read `ev.ActualInstance`, or call `ev.GetMessageReceivedEvent()` and the other `Get…Event()` methods. It throws on an event type or a field that this version of the SDK doesn't know. The API adds both within v1, so keep the SDK current, or read the body with `JObject.Parse` where an unknown event mustn't fail the request.

## Use with AI agents

The same API key works with the Inbox MCP server at `https://api.inbox.elasticemail.com/mcp`. Every operation in this SDK is also an MCP tool with the same arguments and scopes. For agent frameworks that speak [UTCP](https://utcp.io), the manual is at `https://api.inbox.elasticemail.com/v1/utcp`. Setup for Claude, Cursor and other clients is in [elasticemail-inbox-mcp](https://github.com/ElasticEmail/elasticemail-inbox-mcp).

Things to ask an agent once it's connected:

- "Which open conversations in Support have waited more than a day? Group them by topic."
- "Draft a reply to the latest message from jane@example.com saying the refund is done. Add it as a note, don't send it."
- "Find every conversation that mentions order A-1042 and assign them to Maya."
- "Which of my webhook endpoints failed in the last 24 hours, and what did they answer?"

## API limits

<!-- BEGIN GENERATED:api-limits -->
| What | Limit |
| --- | --- |
| Requests | 120 a minute per key, 600 a minute per organization |
| Requests running at once | 8 per key |
| Sends (new email, reply, forward) | 30 a minute per key; 500 an hour and 5,000 a day per organization |
| Search | 30 a minute per key |
| Creating inboxes, domains | 10 an hour per organization |
| Creating webhook endpoints | 20 an hour per organization, 20 endpoints in total |
| Request body | 1 MB; 14 MB on send routes |
| Attachments | 15 per message, 9.5 MB in total |
| Recipients | 50 per message |
| Request time | 30 seconds, then `503` |

Every response carries `RateLimit-Limit`, `RateLimit-Remaining` and `RateLimit-Reset` for the tightest bucket it used. The OpenAPI document lists each operation's buckets under `x-rate-limit`.
<!-- END GENERATED:api-limits -->

## API reference

<!-- BEGIN GENERATED:api-reference -->
All URIs are relative to `https://api.inbox.elasticemail.com/v1`. The SDK covers **38 endpoints** across 8 API classes: `ConversationsApi`, `DomainsApi`, `EventsApi`, `InboxesApi`, `MessagesApi`, `SearchApi`, `TagsApi` and `WebhooksApi`.

<details>
<summary><strong>Show all endpoints</strong></summary>


All URIs are relative to *https://api.inbox.elasticemail.com/v1*

Class | Method | HTTP request | Description
------------ | ------------- | ------------- | -------------
*ConversationsApi* | [**BatchUpdateConversations**](docs/ConversationsApi.md#batchupdateconversations) | **POST** /conversations/batch | Update many conversations
*ConversationsApi* | [**GetConversation**](docs/ConversationsApi.md#getconversation) | **GET** /conversations/{conversation_id} | Get a conversation
*ConversationsApi* | [**ListConversations**](docs/ConversationsApi.md#listconversations) | **GET** /conversations | List conversations
*ConversationsApi* | [**UpdateConversation**](docs/ConversationsApi.md#updateconversation) | **PATCH** /conversations/{conversation_id} | Update a conversation
*DomainsApi* | [**CreateDomain**](docs/DomainsApi.md#createdomain) | **POST** /domains | Add a domain
*DomainsApi* | [**DeleteDomain**](docs/DomainsApi.md#deletedomain) | **DELETE** /domains/{domain} | Delete a domain
*DomainsApi* | [**GetDomain**](docs/DomainsApi.md#getdomain) | **GET** /domains/{domain} | Get a domain
*DomainsApi* | [**GetDomainConnect**](docs/DomainsApi.md#getdomainconnect) | **GET** /domains/{domain}/domain-connect | Get a Domain Connect link for a domain
*DomainsApi* | [**GetDomainZoneFile**](docs/DomainsApi.md#getdomainzonefile) | **GET** /domains/{domain}/zone-file | Get the zone file of a domain
*DomainsApi* | [**ListDomains**](docs/DomainsApi.md#listdomains) | **GET** /domains | List domains
*DomainsApi* | [**VerifyDomain**](docs/DomainsApi.md#verifydomain) | **POST** /domains/{domain}/verify | Verify a domain
*EventsApi* | [**GetEventCheckpoint**](docs/EventsApi.md#geteventcheckpoint) | **GET** /events/checkpoints/{consumer} | Get an event checkpoint
*EventsApi* | [**ListEvents**](docs/EventsApi.md#listevents) | **GET** /events | List events
*EventsApi* | [**PutEventCheckpoint**](docs/EventsApi.md#puteventcheckpoint) | **PUT** /events/checkpoints/{consumer} | Save an event checkpoint
*InboxesApi* | [**CreateInbox**](docs/InboxesApi.md#createinbox) | **POST** /inboxes | Create an inbox
*InboxesApi* | [**DeleteInbox**](docs/InboxesApi.md#deleteinbox) | **DELETE** /inboxes/{inbox_id} | Delete an inbox
*InboxesApi* | [**GetInbox**](docs/InboxesApi.md#getinbox) | **GET** /inboxes/{inbox_id} | Get an inbox
*InboxesApi* | [**ListInboxes**](docs/InboxesApi.md#listinboxes) | **GET** /inboxes | List inboxes
*InboxesApi* | [**UpdateInbox**](docs/InboxesApi.md#updateinbox) | **PATCH** /inboxes/{inbox_id} | Update an inbox
*MessagesApi* | [**AddNote**](docs/MessagesApi.md#addnote) | **POST** /conversations/{conversation_id}/notes | Add an internal note
*MessagesApi* | [**ForwardMessage**](docs/MessagesApi.md#forwardmessage) | **POST** /messages/{message_id}/forward | Forward a message
*MessagesApi* | [**GetMessage**](docs/MessagesApi.md#getmessage) | **GET** /messages/{message_id} | Get a message
*MessagesApi* | [**GetMessageAttachment**](docs/MessagesApi.md#getmessageattachment) | **GET** /messages/{message_id}/attachments/{attachment_id} | Get a download URL for an attachment
*MessagesApi* | [**ListConversationMessages**](docs/MessagesApi.md#listconversationmessages) | **GET** /conversations/{conversation_id}/messages | List the messages of a conversation
*MessagesApi* | [**ReplyToMessage**](docs/MessagesApi.md#replytomessage) | **POST** /messages/{message_id}/reply | Reply to a message
*MessagesApi* | [**SendEmail**](docs/MessagesApi.md#sendemail) | **POST** /inboxes/{inbox_id}/messages | Send a new e-mail
*MessagesApi* | [**SetMessageTags**](docs/MessagesApi.md#setmessagetags) | **PUT** /messages/{message_id}/tags | Set the tags of a message
*SearchApi* | [**SearchMessages**](docs/SearchApi.md#searchmessages) | **POST** /search | Search messages
*TagsApi* | [**ListTags**](docs/TagsApi.md#listtags) | **GET** /tags | List tags
*WebhooksApi* | [**CreateWebhook**](docs/WebhooksApi.md#createwebhook) | **POST** /webhooks | Create a webhook endpoint
*WebhooksApi* | [**DeleteWebhook**](docs/WebhooksApi.md#deletewebhook) | **DELETE** /webhooks/{webhook_id} | Delete a webhook endpoint
*WebhooksApi* | [**GetWebhook**](docs/WebhooksApi.md#getwebhook) | **GET** /webhooks/{webhook_id} | Get a webhook endpoint
*WebhooksApi* | [**ListWebhookDeliveries**](docs/WebhooksApi.md#listwebhookdeliveries) | **GET** /webhooks/{webhook_id}/deliveries | List deliveries of a webhook
*WebhooksApi* | [**ListWebhooks**](docs/WebhooksApi.md#listwebhooks) | **GET** /webhooks | List webhook endpoints
*WebhooksApi* | [**RedeliverWebhookDelivery**](docs/WebhooksApi.md#redeliverwebhookdelivery) | **POST** /webhooks/{webhook_id}/deliveries/{delivery_id}/redeliver | Redeliver an event
*WebhooksApi* | [**RotateWebhookSecret**](docs/WebhooksApi.md#rotatewebhooksecret) | **POST** /webhooks/{webhook_id}/rotate-secret | Rotate the signing secret
*WebhooksApi* | [**TestWebhook**](docs/WebhooksApi.md#testwebhook) | **POST** /webhooks/{webhook_id}/test | Send a test ping
*WebhooksApi* | [**UpdateWebhook**](docs/WebhooksApi.md#updatewebhook) | **PATCH** /webhooks/{webhook_id} | Update a webhook endpoint


</details>
<!-- END GENERATED:api-reference -->

## Models

<!-- BEGIN GENERATED:models -->
<details>
<summary><strong>Show all 90 models</strong></summary>

 - [Model.AddNoteRequest](docs/AddNoteRequest.md)
 - [Model.AddNoteResponse](docs/AddNoteResponse.md)
 - [Model.AttachmentDownload](docs/AttachmentDownload.md)
 - [Model.AttachmentInput](docs/AttachmentInput.md)
 - [Model.AttachmentMeta](docs/AttachmentMeta.md)
 - [Model.BatchUpdateConversationsRequest](docs/BatchUpdateConversationsRequest.md)
 - [Model.BatchUpdateConversationsResponse](docs/BatchUpdateConversationsResponse.md)
 - [Model.Conversation](docs/Conversation.md)
 - [Model.ConversationAssignedEvent](docs/ConversationAssignedEvent.md)
 - [Model.ConversationAssignedEventData](docs/ConversationAssignedEventData.md)
 - [Model.ConversationBatchResult](docs/ConversationBatchResult.md)
 - [Model.ConversationStatusChangedEvent](docs/ConversationStatusChangedEvent.md)
 - [Model.ConversationStatusChangedEventData](docs/ConversationStatusChangedEventData.md)
 - [Model.CreateDomainRequest](docs/CreateDomainRequest.md)
 - [Model.CreateDomainResponse](docs/CreateDomainResponse.md)
 - [Model.CreateInboxRequest](docs/CreateInboxRequest.md)
 - [Model.CreateInboxResponse](docs/CreateInboxResponse.md)
 - [Model.CreateWebhookRequest](docs/CreateWebhookRequest.md)
 - [Model.CreateWebhookResponse](docs/CreateWebhookResponse.md)
 - [Model.DeleteDomainResponse](docs/DeleteDomainResponse.md)
 - [Model.DeleteInboxResponse](docs/DeleteInboxResponse.md)
 - [Model.DeleteWebhookResponse](docs/DeleteWebhookResponse.md)
 - [Model.Domain](docs/Domain.md)
 - [Model.DomainConnect](docs/DomainConnect.md)
 - [Model.DomainDnsRecord](docs/DomainDnsRecord.md)
 - [Model.DomainVerifiedEvent](docs/DomainVerifiedEvent.md)
 - [Model.DomainVerifiedEventData](docs/DomainVerifiedEventData.md)
 - [Model.Event](docs/Event.md)
 - [Model.EventCheckpoint](docs/EventCheckpoint.md)
 - [Model.FieldError](docs/FieldError.md)
 - [Model.ForwardMessageRequest](docs/ForwardMessageRequest.md)
 - [Model.ForwardMessageResponse](docs/ForwardMessageResponse.md)
 - [Model.GetConversationResponse](docs/GetConversationResponse.md)
 - [Model.GetDomainConnectResponse](docs/GetDomainConnectResponse.md)
 - [Model.GetDomainResponse](docs/GetDomainResponse.md)
 - [Model.GetEventCheckpointResponse](docs/GetEventCheckpointResponse.md)
 - [Model.GetInboxResponse](docs/GetInboxResponse.md)
 - [Model.GetMessageAttachmentResponse](docs/GetMessageAttachmentResponse.md)
 - [Model.GetMessageResponse](docs/GetMessageResponse.md)
 - [Model.GetWebhookResponse](docs/GetWebhookResponse.md)
 - [Model.Inbox](docs/Inbox.md)
 - [Model.ListConversationMessagesResponse](docs/ListConversationMessagesResponse.md)
 - [Model.ListConversationsResponse](docs/ListConversationsResponse.md)
 - [Model.ListDomainsResponse](docs/ListDomainsResponse.md)
 - [Model.ListEventsResponse](docs/ListEventsResponse.md)
 - [Model.ListInboxesResponse](docs/ListInboxesResponse.md)
 - [Model.ListTagsResponse](docs/ListTagsResponse.md)
 - [Model.ListWebhookDeliveriesResponse](docs/ListWebhookDeliveriesResponse.md)
 - [Model.ListWebhooksResponse](docs/ListWebhooksResponse.md)
 - [Model.Message](docs/Message.md)
 - [Model.MessageEventData](docs/MessageEventData.md)
 - [Model.MessageFailedEvent](docs/MessageFailedEvent.md)
 - [Model.MessageFailedEventData](docs/MessageFailedEventData.md)
 - [Model.MessageOpenedEvent](docs/MessageOpenedEvent.md)
 - [Model.MessageOpenedEventData](docs/MessageOpenedEventData.md)
 - [Model.MessageReceivedEvent](docs/MessageReceivedEvent.md)
 - [Model.MessageSentEvent](docs/MessageSentEvent.md)
 - [Model.MessageSpamEvent](docs/MessageSpamEvent.md)
 - [Model.NextAction](docs/NextAction.md)
 - [Model.Note](docs/Note.md)
 - [Model.PingEvent](docs/PingEvent.md)
 - [Model.PingEventData](docs/PingEventData.md)
 - [Model.Problem](docs/Problem.md)
 - [Model.PutEventCheckpointRequest](docs/PutEventCheckpointRequest.md)
 - [Model.PutEventCheckpointResponse](docs/PutEventCheckpointResponse.md)
 - [Model.RedeliverWebhookDeliveryResponse](docs/RedeliverWebhookDeliveryResponse.md)
 - [Model.Remedy](docs/Remedy.md)
 - [Model.ReplyToMessageRequest](docs/ReplyToMessageRequest.md)
 - [Model.ReplyToMessageResponse](docs/ReplyToMessageResponse.md)
 - [Model.RotateWebhookSecretResponse](docs/RotateWebhookSecretResponse.md)
 - [Model.SearchHit](docs/SearchHit.md)
 - [Model.SearchMessagesRequest](docs/SearchMessagesRequest.md)
 - [Model.SearchMessagesResponse](docs/SearchMessagesResponse.md)
 - [Model.SendEmailRequest](docs/SendEmailRequest.md)
 - [Model.SendEmailResponse](docs/SendEmailResponse.md)
 - [Model.SentMessage](docs/SentMessage.md)
 - [Model.SetMessageTagsRequest](docs/SetMessageTagsRequest.md)
 - [Model.SetMessageTagsResponse](docs/SetMessageTagsResponse.md)
 - [Model.Tag](docs/Tag.md)
 - [Model.TestWebhookResponse](docs/TestWebhookResponse.md)
 - [Model.UpdateConversationRequest](docs/UpdateConversationRequest.md)
 - [Model.UpdateConversationResponse](docs/UpdateConversationResponse.md)
 - [Model.UpdateInboxRequest](docs/UpdateInboxRequest.md)
 - [Model.UpdateInboxResponse](docs/UpdateInboxResponse.md)
 - [Model.UpdateWebhookRequest](docs/UpdateWebhookRequest.md)
 - [Model.UpdateWebhookResponse](docs/UpdateWebhookResponse.md)
 - [Model.VerifyDomainResponse](docs/VerifyDomainResponse.md)
 - [Model.Webhook](docs/Webhook.md)
 - [Model.WebhookDelivery](docs/WebhookDelivery.md)
 - [Model.WebhookWithSecret](docs/WebhookWithSecret.md)


</details>
<!-- END GENERATED:models -->

## Versioning

<!-- BEGIN GENERATED:versioning -->
The SDK follows the Elastic Email Inbox API v1. Package versions and release notes are listed on [NuGet](https://www.nuget.org/packages/ElasticEmail.Inbox#versions-body-tab) and in [GitHub Releases](https://github.com/ElasticEmail/elasticemail-inbox-csharp/releases).

The API is versioned in its path (`/v1`) and only grows within a version: new operations, new optional fields, new event types. Write your code to ignore fields and event types it doesn't know.

<details>
<summary>Build details</summary>

- API version: 1.0.0
- SDK version: 1.0.0
- Generator version: 7.27.0
- Build package: `org.openapitools.codegen.languages.CSharpClientCodegen`

</details>
<!-- END GENERATED:versioning -->

## Contributing

<!-- BEGIN GENERATED:contributing -->
Contributions are welcome. Most of this SDK is generated from the Elastic Email Inbox OpenAPI document, and a change to generated code here is overwritten by the next release. Read [CONTRIBUTING.md](CONTRIBUTING.md) before opening a pull request.

- 🐛 [Report a bug](https://github.com/ElasticEmail/elasticemail-inbox-csharp/issues/new?template=bug_report.md)
- 💡 [Request a feature](https://github.com/ElasticEmail/elasticemail-inbox-csharp/issues/new?template=feature_request.md)
- 🔒 [Report a security issue](SECURITY.md)

This project follows the [Contributor Covenant Code of Conduct](CODE_OF_CONDUCT.md).
<!-- END GENERATED:contributing -->

## Support

<!-- BEGIN GENERATED:support -->
> [!IMPORTANT]
> The fastest way to get help is the **chat widget in [Elastic Email Inbox](https://inbox.elasticemail.com)**. Support can help with your account, inboxes, domains and API questions.

- 💬 [Chat with support in Inbox](https://inbox.elasticemail.com) (preferred)
- 📄 [OpenAPI document](https://api.inbox.elasticemail.com/v1/openapi.json)
- 🤖 [MCP server setup](https://github.com/ElasticEmail/elasticemail-inbox-mcp)
- 🐛 [GitHub issues](https://github.com/ElasticEmail/elasticemail-inbox-csharp/issues), for bugs in this SDK only
<!-- END GENERATED:support -->

## License

<!-- BEGIN GENERATED:license -->
Released under the [MIT License](LICENSE). Copyright © 2026 Elastic Email.
<!-- END GENERATED:license -->
