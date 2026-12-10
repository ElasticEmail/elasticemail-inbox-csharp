# ElasticEmail.Inbox.Api.WebhooksApi

All URIs are relative to *https://api.inbox.elasticemail.com/v1*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**CreateWebhook**](WebhooksApi.md#createwebhook) | **POST** /webhooks | Create a webhook endpoint |
| [**DeleteWebhook**](WebhooksApi.md#deletewebhook) | **DELETE** /webhooks/{webhook_id} | Delete a webhook endpoint |
| [**GetWebhook**](WebhooksApi.md#getwebhook) | **GET** /webhooks/{webhook_id} | Get a webhook endpoint |
| [**ListWebhookDeliveries**](WebhooksApi.md#listwebhookdeliveries) | **GET** /webhooks/{webhook_id}/deliveries | List deliveries of a webhook |
| [**ListWebhooks**](WebhooksApi.md#listwebhooks) | **GET** /webhooks | List webhook endpoints |
| [**RedeliverWebhookDelivery**](WebhooksApi.md#redeliverwebhookdelivery) | **POST** /webhooks/{webhook_id}/deliveries/{delivery_id}/redeliver | Redeliver an event |
| [**RotateWebhookSecret**](WebhooksApi.md#rotatewebhooksecret) | **POST** /webhooks/{webhook_id}/rotate-secret | Rotate the signing secret |
| [**TestWebhook**](WebhooksApi.md#testwebhook) | **POST** /webhooks/{webhook_id}/test | Send a test ping |
| [**UpdateWebhook**](WebhooksApi.md#updatewebhook) | **PATCH** /webhooks/{webhook_id} | Update a webhook endpoint |

<a id="createwebhook"></a>
# **CreateWebhook**
> CreateWebhookResponse CreateWebhook (CreateWebhookRequest createWebhookRequest, string idempotencyKey = null)

Create a webhook endpoint

Register an https endpoint for events. The response carries the signing secret once; verify every request with it (Standard Webhooks: `webhook-id`, `webhook-timestamp`, `webhook-signature`).

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class CreateWebhookExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new WebhooksApi(config);
            var createWebhookRequest = new CreateWebhookRequest(); // CreateWebhookRequest | 
            var idempotencyKey = "idempotencyKey_example";  // string | Client-generated key (1-128 of A-Z a-z 0-9 _ -). A retry with the same key and body within 24 h returns the stored response with `Idempotent-Replay: true`; the same key with a different body is a 409 `idempotency_key_reused`. (optional) 

            try
            {
                // Create a webhook endpoint
                CreateWebhookResponse result = apiInstance.CreateWebhook(createWebhookRequest, idempotencyKey);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling WebhooksApi.CreateWebhook: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreateWebhookWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create a webhook endpoint
    ApiResponse<CreateWebhookResponse> response = apiInstance.CreateWebhookWithHttpInfo(createWebhookRequest, idempotencyKey);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling WebhooksApi.CreateWebhookWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **createWebhookRequest** | [**CreateWebhookRequest**](CreateWebhookRequest.md) |  |  |
| **idempotencyKey** | **string** | Client-generated key (1-128 of A-Z a-z 0-9 _ -). A retry with the same key and body within 24 h returns the stored response with &#x60;Idempotent-Replay: true&#x60;; the same key with a different body is a 409 &#x60;idempotency_key_reused&#x60;. | [optional]  |

### Return type

[**CreateWebhookResponse**](CreateWebhookResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Create a webhook endpoint |  * Idempotent-Replay -  <br>  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **400** | Malformed request. Codes: &#x60;invalid_json&#x60;, &#x60;invalid_idempotency_key&#x60;. |  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **404** | Not found. Codes: &#x60;route_not_found&#x60;, &#x60;resource_not_found&#x60;, &#x60;inbox_not_found&#x60;, &#x60;conversation_not_found&#x60;, &#x60;message_not_found&#x60;, &#x60;attachment_not_found&#x60;, &#x60;webhook_not_found&#x60;, &#x60;webhook_delivery_not_found&#x60;, &#x60;event_checkpoint_not_found&#x60;, &#x60;domain_not_registered&#x60;. |  * X-Request-Id -  <br>  |
| **409** | Conflict. Codes: &#x60;idempotency_key_reused&#x60;, &#x60;idempotency_request_in_flight&#x60;, &#x60;conflict&#x60;, &#x60;inbox_already_exists&#x60;, &#x60;conversation_in_spam&#x60;, &#x60;webhook_disabled&#x60;, &#x60;webhook_endpoint_limit&#x60;, &#x60;idempotency_outcome_unknown&#x60;, &#x60;domain_already_exists&#x60;. |  * X-Request-Id -  <br>  |
| **413** | Body over 1 MB (14 MB on send routes), or attachments over 9.5 MB. Codes: &#x60;payload_too_large&#x60;, &#x60;attachment_too_large&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |
| **503** | Temporarily unavailable. Codes: &#x60;operation_timeout&#x60;, &#x60;idempotency_unavailable&#x60;, &#x60;webhook_secret_storage_unavailable&#x60;, &#x60;key_check_unavailable&#x60;, &#x60;webhook_redelivery_unavailable&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="deletewebhook"></a>
# **DeleteWebhook**
> DeleteWebhookResponse DeleteWebhook (string webhookId)

Delete a webhook endpoint

Delete the endpoint. Queued retries stop; the event feed keeps the events.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class DeleteWebhookExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new WebhooksApi(config);
            var webhookId = 6650f0c2a1b2c3d4e5f60718;  // string | Webhook endpoint id

            try
            {
                // Delete a webhook endpoint
                DeleteWebhookResponse result = apiInstance.DeleteWebhook(webhookId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling WebhooksApi.DeleteWebhook: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteWebhookWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a webhook endpoint
    ApiResponse<DeleteWebhookResponse> response = apiInstance.DeleteWebhookWithHttpInfo(webhookId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling WebhooksApi.DeleteWebhookWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **webhookId** | **string** | Webhook endpoint id |  |

### Return type

[**DeleteWebhookResponse**](DeleteWebhookResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Delete a webhook endpoint |  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **404** | Not found. Codes: &#x60;route_not_found&#x60;, &#x60;resource_not_found&#x60;, &#x60;inbox_not_found&#x60;, &#x60;conversation_not_found&#x60;, &#x60;message_not_found&#x60;, &#x60;attachment_not_found&#x60;, &#x60;webhook_not_found&#x60;, &#x60;webhook_delivery_not_found&#x60;, &#x60;event_checkpoint_not_found&#x60;, &#x60;domain_not_registered&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getwebhook"></a>
# **GetWebhook**
> GetWebhookResponse GetWebhook (string webhookId)

Get a webhook endpoint

Read one webhook endpoint, including its failure streak and why it was disabled. The signing secret is never returned here.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class GetWebhookExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new WebhooksApi(config);
            var webhookId = 6650f0c2a1b2c3d4e5f60718;  // string | Webhook endpoint id

            try
            {
                // Get a webhook endpoint
                GetWebhookResponse result = apiInstance.GetWebhook(webhookId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling WebhooksApi.GetWebhook: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetWebhookWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get a webhook endpoint
    ApiResponse<GetWebhookResponse> response = apiInstance.GetWebhookWithHttpInfo(webhookId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling WebhooksApi.GetWebhookWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **webhookId** | **string** | Webhook endpoint id |  |

### Return type

[**GetWebhookResponse**](GetWebhookResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Get a webhook endpoint |  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **404** | Not found. Codes: &#x60;route_not_found&#x60;, &#x60;resource_not_found&#x60;, &#x60;inbox_not_found&#x60;, &#x60;conversation_not_found&#x60;, &#x60;message_not_found&#x60;, &#x60;attachment_not_found&#x60;, &#x60;webhook_not_found&#x60;, &#x60;webhook_delivery_not_found&#x60;, &#x60;event_checkpoint_not_found&#x60;, &#x60;domain_not_registered&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="listwebhookdeliveries"></a>
# **ListWebhookDeliveries**
> ListWebhookDeliveriesResponse ListWebhookDeliveries (string webhookId, int? limit = null, string cursor = null)

List deliveries of a webhook

Recent delivery attempts to this endpoint, newest first: status, response code, duration, error and next retry (kept 30 days).

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class ListWebhookDeliveriesExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new WebhooksApi(config);
            var webhookId = 6650f0c2a1b2c3d4e5f60718;  // string | Webhook endpoint id
            var limit = 20;  // int? | Page size, 1-100 (optional)  (default to 20)
            var cursor = "cursor_example";  // string | `next_cursor` from the previous page (optional) 

            try
            {
                // List deliveries of a webhook
                ListWebhookDeliveriesResponse result = apiInstance.ListWebhookDeliveries(webhookId, limit, cursor);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling WebhooksApi.ListWebhookDeliveries: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListWebhookDeliveriesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List deliveries of a webhook
    ApiResponse<ListWebhookDeliveriesResponse> response = apiInstance.ListWebhookDeliveriesWithHttpInfo(webhookId, limit, cursor);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling WebhooksApi.ListWebhookDeliveriesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **webhookId** | **string** | Webhook endpoint id |  |
| **limit** | **int?** | Page size, 1-100 | [optional] [default to 20] |
| **cursor** | **string** | &#x60;next_cursor&#x60; from the previous page | [optional]  |

### Return type

[**ListWebhookDeliveriesResponse**](ListWebhookDeliveriesResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | List deliveries of a webhook |  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **404** | Not found. Codes: &#x60;route_not_found&#x60;, &#x60;resource_not_found&#x60;, &#x60;inbox_not_found&#x60;, &#x60;conversation_not_found&#x60;, &#x60;message_not_found&#x60;, &#x60;attachment_not_found&#x60;, &#x60;webhook_not_found&#x60;, &#x60;webhook_delivery_not_found&#x60;, &#x60;event_checkpoint_not_found&#x60;, &#x60;domain_not_registered&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="listwebhooks"></a>
# **ListWebhooks**
> ListWebhooksResponse ListWebhooks (int? limit = null, string cursor = null)

List webhook endpoints

List the webhook endpoints of the organization, newest first. A key restricted to inboxes only sees endpoints filtered to its inboxes.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class ListWebhooksExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new WebhooksApi(config);
            var limit = 20;  // int? | Page size, 1-100 (optional)  (default to 20)
            var cursor = "cursor_example";  // string | `next_cursor` from the previous page (optional) 

            try
            {
                // List webhook endpoints
                ListWebhooksResponse result = apiInstance.ListWebhooks(limit, cursor);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling WebhooksApi.ListWebhooks: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListWebhooksWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List webhook endpoints
    ApiResponse<ListWebhooksResponse> response = apiInstance.ListWebhooksWithHttpInfo(limit, cursor);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling WebhooksApi.ListWebhooksWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **limit** | **int?** | Page size, 1-100 | [optional] [default to 20] |
| **cursor** | **string** | &#x60;next_cursor&#x60; from the previous page | [optional]  |

### Return type

[**ListWebhooksResponse**](ListWebhooksResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | List webhook endpoints |  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="redeliverwebhookdelivery"></a>
# **RedeliverWebhookDelivery**
> RedeliverWebhookDeliveryResponse RedeliverWebhookDelivery (string webhookId, string deliveryId, string idempotencyKey = null, Object body = null)

Redeliver an event

Send the delivery again (same event id and payload, fresh retry schedule).

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class RedeliverWebhookDeliveryExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new WebhooksApi(config);
            var webhookId = 6650f0c2a1b2c3d4e5f60718;  // string | Webhook endpoint id
            var deliveryId = "deliveryId_example";  // string | Delivery id
            var idempotencyKey = "idempotencyKey_example";  // string | Client-generated key (1-128 of A-Z a-z 0-9 _ -). A retry with the same key and body within 24 h returns the stored response with `Idempotent-Replay: true`; the same key with a different body is a 409 `idempotency_key_reused`. (optional) 
            var body = null;  // Object |  (optional) 

            try
            {
                // Redeliver an event
                RedeliverWebhookDeliveryResponse result = apiInstance.RedeliverWebhookDelivery(webhookId, deliveryId, idempotencyKey, body);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling WebhooksApi.RedeliverWebhookDelivery: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the RedeliverWebhookDeliveryWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Redeliver an event
    ApiResponse<RedeliverWebhookDeliveryResponse> response = apiInstance.RedeliverWebhookDeliveryWithHttpInfo(webhookId, deliveryId, idempotencyKey, body);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling WebhooksApi.RedeliverWebhookDeliveryWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **webhookId** | **string** | Webhook endpoint id |  |
| **deliveryId** | **string** | Delivery id |  |
| **idempotencyKey** | **string** | Client-generated key (1-128 of A-Z a-z 0-9 _ -). A retry with the same key and body within 24 h returns the stored response with &#x60;Idempotent-Replay: true&#x60;; the same key with a different body is a 409 &#x60;idempotency_key_reused&#x60;. | [optional]  |
| **body** | **Object** |  | [optional]  |

### Return type

[**RedeliverWebhookDeliveryResponse**](RedeliverWebhookDeliveryResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **202** | Redeliver an event |  * Idempotent-Replay -  <br>  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **400** | Malformed request. Codes: &#x60;invalid_json&#x60;, &#x60;invalid_idempotency_key&#x60;. |  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **404** | Not found. Codes: &#x60;route_not_found&#x60;, &#x60;resource_not_found&#x60;, &#x60;inbox_not_found&#x60;, &#x60;conversation_not_found&#x60;, &#x60;message_not_found&#x60;, &#x60;attachment_not_found&#x60;, &#x60;webhook_not_found&#x60;, &#x60;webhook_delivery_not_found&#x60;, &#x60;event_checkpoint_not_found&#x60;, &#x60;domain_not_registered&#x60;. |  * X-Request-Id -  <br>  |
| **409** | Conflict. Codes: &#x60;idempotency_key_reused&#x60;, &#x60;idempotency_request_in_flight&#x60;, &#x60;conflict&#x60;, &#x60;inbox_already_exists&#x60;, &#x60;conversation_in_spam&#x60;, &#x60;webhook_disabled&#x60;, &#x60;webhook_endpoint_limit&#x60;, &#x60;idempotency_outcome_unknown&#x60;, &#x60;domain_already_exists&#x60;. |  * X-Request-Id -  <br>  |
| **413** | Body over 1 MB (14 MB on send routes), or attachments over 9.5 MB. Codes: &#x60;payload_too_large&#x60;, &#x60;attachment_too_large&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |
| **503** | Temporarily unavailable. Codes: &#x60;operation_timeout&#x60;, &#x60;idempotency_unavailable&#x60;, &#x60;webhook_secret_storage_unavailable&#x60;, &#x60;key_check_unavailable&#x60;, &#x60;webhook_redelivery_unavailable&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="rotatewebhooksecret"></a>
# **RotateWebhookSecret**
> RotateWebhookSecretResponse RotateWebhookSecret (string webhookId, string idempotencyKey = null, Object body = null)

Rotate the signing secret

Issue a new signing secret, returned once. For 24 hours requests carry two signatures (new and old secret) so receivers can switch without dropping events.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class RotateWebhookSecretExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new WebhooksApi(config);
            var webhookId = 6650f0c2a1b2c3d4e5f60718;  // string | Webhook endpoint id
            var idempotencyKey = "idempotencyKey_example";  // string | Client-generated key (1-128 of A-Z a-z 0-9 _ -). A retry with the same key and body within 24 h returns the stored response with `Idempotent-Replay: true`; the same key with a different body is a 409 `idempotency_key_reused`. (optional) 
            var body = null;  // Object |  (optional) 

            try
            {
                // Rotate the signing secret
                RotateWebhookSecretResponse result = apiInstance.RotateWebhookSecret(webhookId, idempotencyKey, body);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling WebhooksApi.RotateWebhookSecret: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the RotateWebhookSecretWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Rotate the signing secret
    ApiResponse<RotateWebhookSecretResponse> response = apiInstance.RotateWebhookSecretWithHttpInfo(webhookId, idempotencyKey, body);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling WebhooksApi.RotateWebhookSecretWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **webhookId** | **string** | Webhook endpoint id |  |
| **idempotencyKey** | **string** | Client-generated key (1-128 of A-Z a-z 0-9 _ -). A retry with the same key and body within 24 h returns the stored response with &#x60;Idempotent-Replay: true&#x60;; the same key with a different body is a 409 &#x60;idempotency_key_reused&#x60;. | [optional]  |
| **body** | **Object** |  | [optional]  |

### Return type

[**RotateWebhookSecretResponse**](RotateWebhookSecretResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Rotate the signing secret |  * Idempotent-Replay -  <br>  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **400** | Malformed request. Codes: &#x60;invalid_json&#x60;, &#x60;invalid_idempotency_key&#x60;. |  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **404** | Not found. Codes: &#x60;route_not_found&#x60;, &#x60;resource_not_found&#x60;, &#x60;inbox_not_found&#x60;, &#x60;conversation_not_found&#x60;, &#x60;message_not_found&#x60;, &#x60;attachment_not_found&#x60;, &#x60;webhook_not_found&#x60;, &#x60;webhook_delivery_not_found&#x60;, &#x60;event_checkpoint_not_found&#x60;, &#x60;domain_not_registered&#x60;. |  * X-Request-Id -  <br>  |
| **409** | Conflict. Codes: &#x60;idempotency_key_reused&#x60;, &#x60;idempotency_request_in_flight&#x60;, &#x60;conflict&#x60;, &#x60;inbox_already_exists&#x60;, &#x60;conversation_in_spam&#x60;, &#x60;webhook_disabled&#x60;, &#x60;webhook_endpoint_limit&#x60;, &#x60;idempotency_outcome_unknown&#x60;, &#x60;domain_already_exists&#x60;. |  * X-Request-Id -  <br>  |
| **413** | Body over 1 MB (14 MB on send routes), or attachments over 9.5 MB. Codes: &#x60;payload_too_large&#x60;, &#x60;attachment_too_large&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |
| **503** | Temporarily unavailable. Codes: &#x60;operation_timeout&#x60;, &#x60;idempotency_unavailable&#x60;, &#x60;webhook_secret_storage_unavailable&#x60;, &#x60;key_check_unavailable&#x60;, &#x60;webhook_redelivery_unavailable&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="testwebhook"></a>
# **TestWebhook**
> TestWebhookResponse TestWebhook (string webhookId, string idempotencyKey = null, Object body = null)

Send a test ping

Queue a signed `ping` event to this endpoint only. Check the result with the deliveries list a few seconds later.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class TestWebhookExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new WebhooksApi(config);
            var webhookId = 6650f0c2a1b2c3d4e5f60718;  // string | Webhook endpoint id
            var idempotencyKey = "idempotencyKey_example";  // string | Client-generated key (1-128 of A-Z a-z 0-9 _ -). A retry with the same key and body within 24 h returns the stored response with `Idempotent-Replay: true`; the same key with a different body is a 409 `idempotency_key_reused`. (optional) 
            var body = null;  // Object |  (optional) 

            try
            {
                // Send a test ping
                TestWebhookResponse result = apiInstance.TestWebhook(webhookId, idempotencyKey, body);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling WebhooksApi.TestWebhook: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the TestWebhookWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Send a test ping
    ApiResponse<TestWebhookResponse> response = apiInstance.TestWebhookWithHttpInfo(webhookId, idempotencyKey, body);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling WebhooksApi.TestWebhookWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **webhookId** | **string** | Webhook endpoint id |  |
| **idempotencyKey** | **string** | Client-generated key (1-128 of A-Z a-z 0-9 _ -). A retry with the same key and body within 24 h returns the stored response with &#x60;Idempotent-Replay: true&#x60;; the same key with a different body is a 409 &#x60;idempotency_key_reused&#x60;. | [optional]  |
| **body** | **Object** |  | [optional]  |

### Return type

[**TestWebhookResponse**](TestWebhookResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **202** | Send a test ping |  * Idempotent-Replay -  <br>  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **400** | Malformed request. Codes: &#x60;invalid_json&#x60;, &#x60;invalid_idempotency_key&#x60;. |  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **404** | Not found. Codes: &#x60;route_not_found&#x60;, &#x60;resource_not_found&#x60;, &#x60;inbox_not_found&#x60;, &#x60;conversation_not_found&#x60;, &#x60;message_not_found&#x60;, &#x60;attachment_not_found&#x60;, &#x60;webhook_not_found&#x60;, &#x60;webhook_delivery_not_found&#x60;, &#x60;event_checkpoint_not_found&#x60;, &#x60;domain_not_registered&#x60;. |  * X-Request-Id -  <br>  |
| **409** | Conflict. Codes: &#x60;idempotency_key_reused&#x60;, &#x60;idempotency_request_in_flight&#x60;, &#x60;conflict&#x60;, &#x60;inbox_already_exists&#x60;, &#x60;conversation_in_spam&#x60;, &#x60;webhook_disabled&#x60;, &#x60;webhook_endpoint_limit&#x60;, &#x60;idempotency_outcome_unknown&#x60;, &#x60;domain_already_exists&#x60;. |  * X-Request-Id -  <br>  |
| **413** | Body over 1 MB (14 MB on send routes), or attachments over 9.5 MB. Codes: &#x60;payload_too_large&#x60;, &#x60;attachment_too_large&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |
| **503** | Temporarily unavailable. Codes: &#x60;operation_timeout&#x60;, &#x60;idempotency_unavailable&#x60;, &#x60;webhook_secret_storage_unavailable&#x60;, &#x60;key_check_unavailable&#x60;, &#x60;webhook_redelivery_unavailable&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="updatewebhook"></a>
# **UpdateWebhook**
> UpdateWebhookResponse UpdateWebhook (string webhookId, UpdateWebhookRequest updateWebhookRequest = null)

Update a webhook endpoint

Change the URL, event types, inbox filter, description, or enable / disable the endpoint. Enabling clears `disabled_reason` and the failure streak.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class UpdateWebhookExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new WebhooksApi(config);
            var webhookId = 6650f0c2a1b2c3d4e5f60718;  // string | Webhook endpoint id
            var updateWebhookRequest = new UpdateWebhookRequest(); // UpdateWebhookRequest |  (optional) 

            try
            {
                // Update a webhook endpoint
                UpdateWebhookResponse result = apiInstance.UpdateWebhook(webhookId, updateWebhookRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling WebhooksApi.UpdateWebhook: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the UpdateWebhookWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update a webhook endpoint
    ApiResponse<UpdateWebhookResponse> response = apiInstance.UpdateWebhookWithHttpInfo(webhookId, updateWebhookRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling WebhooksApi.UpdateWebhookWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **webhookId** | **string** | Webhook endpoint id |  |
| **updateWebhookRequest** | [**UpdateWebhookRequest**](UpdateWebhookRequest.md) |  | [optional]  |

### Return type

[**UpdateWebhookResponse**](UpdateWebhookResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Update a webhook endpoint |  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **400** | Malformed request. Codes: &#x60;invalid_json&#x60;, &#x60;invalid_idempotency_key&#x60;. |  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **404** | Not found. Codes: &#x60;route_not_found&#x60;, &#x60;resource_not_found&#x60;, &#x60;inbox_not_found&#x60;, &#x60;conversation_not_found&#x60;, &#x60;message_not_found&#x60;, &#x60;attachment_not_found&#x60;, &#x60;webhook_not_found&#x60;, &#x60;webhook_delivery_not_found&#x60;, &#x60;event_checkpoint_not_found&#x60;, &#x60;domain_not_registered&#x60;. |  * X-Request-Id -  <br>  |
| **413** | Body over 1 MB (14 MB on send routes), or attachments over 9.5 MB. Codes: &#x60;payload_too_large&#x60;, &#x60;attachment_too_large&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

