# ElasticEmail.Inbox.Api.EventsApi

All URIs are relative to *https://api.inbox.elasticemail.com/v1*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**GetEventCheckpoint**](EventsApi.md#geteventcheckpoint) | **GET** /events/checkpoints/{consumer} | Get an event checkpoint |
| [**ListEvents**](EventsApi.md#listevents) | **GET** /events | List events |
| [**PutEventCheckpoint**](EventsApi.md#puteventcheckpoint) | **PUT** /events/checkpoints/{consumer} | Save an event checkpoint |

<a id="geteventcheckpoint"></a>
# **GetEventCheckpoint**
> GetEventCheckpointResponse GetEventCheckpoint (string consumer)

Get an event checkpoint

Read a stored feed position. Checkpoints expire with the log (30 days without an update).

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class GetEventCheckpointExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new EventsApi(config);
            var consumer = "consumer_example";  // string | Name of the consuming agent or worker, 1-64 of A-Z a-z 0-9 _ . -

            try
            {
                // Get an event checkpoint
                GetEventCheckpointResponse result = apiInstance.GetEventCheckpoint(consumer);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling EventsApi.GetEventCheckpoint: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetEventCheckpointWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get an event checkpoint
    ApiResponse<GetEventCheckpointResponse> response = apiInstance.GetEventCheckpointWithHttpInfo(consumer);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling EventsApi.GetEventCheckpointWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **consumer** | **string** | Name of the consuming agent or worker, 1-64 of A-Z a-z 0-9 _ . - |  |

### Return type

[**GetEventCheckpointResponse**](GetEventCheckpointResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Get an event checkpoint |  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **404** | Not found. Codes: &#x60;route_not_found&#x60;, &#x60;resource_not_found&#x60;, &#x60;inbox_not_found&#x60;, &#x60;conversation_not_found&#x60;, &#x60;message_not_found&#x60;, &#x60;attachment_not_found&#x60;, &#x60;webhook_not_found&#x60;, &#x60;webhook_delivery_not_found&#x60;, &#x60;event_checkpoint_not_found&#x60;, &#x60;domain_not_registered&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="listevents"></a>
# **ListEvents**
> ListEventsResponse ListEvents (string after = null, DateTime? since = null, List<string> types = null, string inboxId = null, int? limit = null, int? wait = null)

List events

Read the event log oldest first: the same events (and ids) webhooks and the Socket.IO stream carry, kept 30 days. Pass next_cursor back as `after`; with `wait` the call holds until an event arrives (long polling). At-least-once: dedupe on event id.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class ListEventsExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new EventsApi(config);
            var after = "after_example";  // string | `next_cursor` of the previous call (exclusive). Omit to start at the oldest retained event. (optional) 
            var since = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? | Start at the first event at or after this time (instead of `after`) (optional) 
            var types = new List<string>(); // List<string> | Only these event types (comma separated or repeated `types[]`); default all (optional) 
            var inboxId = "inboxId_example";  // string | Only events of this inbox (optional) 
            var limit = 20;  // int? |  (optional)  (default to 20)
            var wait = 0;  // int? | Long poll: when nothing newer than `after` exists, hold up to this many seconds (max 30) for an event (optional)  (default to 0)

            try
            {
                // List events
                ListEventsResponse result = apiInstance.ListEvents(after, since, types, inboxId, limit, wait);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling EventsApi.ListEvents: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListEventsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List events
    ApiResponse<ListEventsResponse> response = apiInstance.ListEventsWithHttpInfo(after, since, types, inboxId, limit, wait);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling EventsApi.ListEventsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **after** | **string** | &#x60;next_cursor&#x60; of the previous call (exclusive). Omit to start at the oldest retained event. | [optional]  |
| **since** | **DateTime?** | Start at the first event at or after this time (instead of &#x60;after&#x60;) | [optional]  |
| **types** | [**List&lt;string&gt;**](string.md) | Only these event types (comma separated or repeated &#x60;types[]&#x60;); default all | [optional]  |
| **inboxId** | **string** | Only events of this inbox | [optional]  |
| **limit** | **int?** |  | [optional] [default to 20] |
| **wait** | **int?** | Long poll: when nothing newer than &#x60;after&#x60; exists, hold up to this many seconds (max 30) for an event | [optional] [default to 0] |

### Return type

[**ListEventsResponse**](ListEventsResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | List events |  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **410** | Past retention. Codes: &#x60;event_cursor_expired&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="puteventcheckpoint"></a>
# **PutEventCheckpoint**
> PutEventCheckpointResponse PutEventCheckpoint (string consumer, PutEventCheckpointRequest putEventCheckpointRequest)

Save an event checkpoint

Store a feed position under a consumer name, so an agent can resume after a restart without keeping state. Per organization; the last write wins.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class PutEventCheckpointExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new EventsApi(config);
            var consumer = "consumer_example";  // string | Name of the consuming agent or worker, 1-64 of A-Z a-z 0-9 _ . -
            var putEventCheckpointRequest = new PutEventCheckpointRequest(); // PutEventCheckpointRequest | 

            try
            {
                // Save an event checkpoint
                PutEventCheckpointResponse result = apiInstance.PutEventCheckpoint(consumer, putEventCheckpointRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling EventsApi.PutEventCheckpoint: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the PutEventCheckpointWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Save an event checkpoint
    ApiResponse<PutEventCheckpointResponse> response = apiInstance.PutEventCheckpointWithHttpInfo(consumer, putEventCheckpointRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling EventsApi.PutEventCheckpointWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **consumer** | **string** | Name of the consuming agent or worker, 1-64 of A-Z a-z 0-9 _ . - |  |
| **putEventCheckpointRequest** | [**PutEventCheckpointRequest**](PutEventCheckpointRequest.md) |  |  |

### Return type

[**PutEventCheckpointResponse**](PutEventCheckpointResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Save an event checkpoint |  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **400** | Malformed request. Codes: &#x60;invalid_json&#x60;, &#x60;invalid_idempotency_key&#x60;. |  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **404** | Not found. Codes: &#x60;route_not_found&#x60;, &#x60;resource_not_found&#x60;, &#x60;inbox_not_found&#x60;, &#x60;conversation_not_found&#x60;, &#x60;message_not_found&#x60;, &#x60;attachment_not_found&#x60;, &#x60;webhook_not_found&#x60;, &#x60;webhook_delivery_not_found&#x60;, &#x60;event_checkpoint_not_found&#x60;, &#x60;domain_not_registered&#x60;. |  * X-Request-Id -  <br>  |
| **410** | Past retention. Codes: &#x60;event_cursor_expired&#x60;. |  * X-Request-Id -  <br>  |
| **413** | Body over 1 MB (14 MB on send routes), or attachments over 9.5 MB. Codes: &#x60;payload_too_large&#x60;, &#x60;attachment_too_large&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

