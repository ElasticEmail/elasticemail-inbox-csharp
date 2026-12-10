# ElasticEmail.Inbox.Api.ConversationsApi

All URIs are relative to *https://api.inbox.elasticemail.com/v1*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**BatchUpdateConversations**](ConversationsApi.md#batchupdateconversations) | **POST** /conversations/batch | Update many conversations |
| [**GetConversation**](ConversationsApi.md#getconversation) | **GET** /conversations/{conversation_id} | Get a conversation |
| [**ListConversations**](ConversationsApi.md#listconversations) | **GET** /conversations | List conversations |
| [**UpdateConversation**](ConversationsApi.md#updateconversation) | **PATCH** /conversations/{conversation_id} | Update a conversation |

<a id="batchupdateconversations"></a>
# **BatchUpdateConversations**
> BatchUpdateConversationsResponse BatchUpdateConversations (BatchUpdateConversationsRequest batchUpdateConversationsRequest, string idempotencyKey = null)

Update many conversations

Set the status and/or the assigned agent of up to 100 conversations in one call, with the Help Desk bulk actions. Per-conversation failures are listed, not thrown. Assignment runs first, then the status for the conversations that were assigned.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class BatchUpdateConversationsExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new ConversationsApi(config);
            var batchUpdateConversationsRequest = new BatchUpdateConversationsRequest(); // BatchUpdateConversationsRequest | 
            var idempotencyKey = "idempotencyKey_example";  // string | Client-generated key (1-128 of A-Z a-z 0-9 _ -). A retry with the same key and body within 24 h returns the stored response with `Idempotent-Replay: true`; the same key with a different body is a 409 `idempotency_key_reused`. (optional) 

            try
            {
                // Update many conversations
                BatchUpdateConversationsResponse result = apiInstance.BatchUpdateConversations(batchUpdateConversationsRequest, idempotencyKey);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ConversationsApi.BatchUpdateConversations: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the BatchUpdateConversationsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update many conversations
    ApiResponse<BatchUpdateConversationsResponse> response = apiInstance.BatchUpdateConversationsWithHttpInfo(batchUpdateConversationsRequest, idempotencyKey);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ConversationsApi.BatchUpdateConversationsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **batchUpdateConversationsRequest** | [**BatchUpdateConversationsRequest**](BatchUpdateConversationsRequest.md) |  |  |
| **idempotencyKey** | **string** | Client-generated key (1-128 of A-Z a-z 0-9 _ -). A retry with the same key and body within 24 h returns the stored response with &#x60;Idempotent-Replay: true&#x60;; the same key with a different body is a 409 &#x60;idempotency_key_reused&#x60;. | [optional]  |

### Return type

[**BatchUpdateConversationsResponse**](BatchUpdateConversationsResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Update many conversations |  * Idempotent-Replay -  <br>  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **400** | Malformed request. Codes: &#x60;invalid_json&#x60;, &#x60;invalid_idempotency_key&#x60;. |  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **409** | Conflict. Codes: &#x60;idempotency_key_reused&#x60;, &#x60;idempotency_request_in_flight&#x60;, &#x60;conflict&#x60;, &#x60;inbox_already_exists&#x60;, &#x60;conversation_in_spam&#x60;, &#x60;webhook_disabled&#x60;, &#x60;webhook_endpoint_limit&#x60;, &#x60;idempotency_outcome_unknown&#x60;, &#x60;domain_already_exists&#x60;. |  * X-Request-Id -  <br>  |
| **413** | Body over 1 MB (14 MB on send routes), or attachments over 9.5 MB. Codes: &#x60;payload_too_large&#x60;, &#x60;attachment_too_large&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |
| **503** | Temporarily unavailable. Codes: &#x60;operation_timeout&#x60;, &#x60;idempotency_unavailable&#x60;, &#x60;webhook_secret_storage_unavailable&#x60;, &#x60;key_check_unavailable&#x60;, &#x60;webhook_redelivery_unavailable&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getconversation"></a>
# **GetConversation**
> GetConversationResponse GetConversation (string conversationId)

Get a conversation

Read one Help Desk conversation: inbox, status, assignee, team, counters and timestamps. Messages are a separate call (list_messages).

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class GetConversationExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new ConversationsApi(config);
            var conversationId = 6650f0c2a1b2c3d4e5f60718;  // string | Conversation id

            try
            {
                // Get a conversation
                GetConversationResponse result = apiInstance.GetConversation(conversationId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ConversationsApi.GetConversation: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetConversationWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get a conversation
    ApiResponse<GetConversationResponse> response = apiInstance.GetConversationWithHttpInfo(conversationId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ConversationsApi.GetConversationWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **conversationId** | **string** | Conversation id |  |

### Return type

[**GetConversationResponse**](GetConversationResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Get a conversation |  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **404** | Not found. Codes: &#x60;route_not_found&#x60;, &#x60;resource_not_found&#x60;, &#x60;inbox_not_found&#x60;, &#x60;conversation_not_found&#x60;, &#x60;message_not_found&#x60;, &#x60;attachment_not_found&#x60;, &#x60;webhook_not_found&#x60;, &#x60;webhook_delivery_not_found&#x60;, &#x60;event_checkpoint_not_found&#x60;, &#x60;domain_not_registered&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="listconversations"></a>
# **ListConversations**
> ListConversationsResponse ListConversations (string inboxId = null, string status = null, string channelType = null, string assigneeId = null, string teamId = null, string tagId = null, bool? isSpam = null, DateTime? createdAfter = null, DateTime? createdBefore = null, DateTime? updatedAfter = null, DateTime? updatedBefore = null, bool? includeTotal = null, int? limit = null, string cursor = null)

List conversations

List Help Desk conversations (email, live chat, SMS), most recent activity first. Filter by inbox, status, assignee, team, tag, channel type and creation or activity dates. Spam is excluded unless is_spam=true. An inbox-restricted key only sees its inboxes. Results include inbox_name. To find conversations in a named inbox, omit inbox_id and match inbox_name, then filter with that row's inbox_id.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class ListConversationsExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new ConversationsApi(config);
            var inboxId = "inboxId_example";  // string | Only conversations of this inbox (channel) (optional) 
            var status = "open";  // string | Simple `open`, `closed` or `snoozed` (matches every stored status it summarises: open = unread, read, active; closed = inactive, done, archived), or one exact stored status (`unread`, `read`, `active`, `inactive`, `snoozed`, `done`, `archived`, as in `status_detail`). (optional) 
            var channelType = "email";  // string |  (optional) 
            var assigneeId = "assigneeId_example";  // string | Assigned agent id, or `none` for conversations without an agent (optional) 
            var teamId = "teamId_example";  // string | Assigned team id, or `none` for conversations without a team (optional) 
            var tagId = "tagId_example";  // string | Only conversations with a message carrying this tag (optional) 
            var isSpam = true;  // bool? | true: only the Spam folder (30-day retention) (optional) 
            var createdAfter = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? | Created at or after (ISO-8601) (optional) 
            var createdBefore = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? | Created before (ISO-8601) (optional) 
            var updatedAfter = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? | Last activity (`updated_at`) at or after (ISO-8601); use it to poll for changes (optional) 
            var updatedBefore = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? | Last activity before (ISO-8601) (optional) 
            var includeTotal = true;  // bool? | Set to true when the user asks how many conversations match. The response then includes total_count, the number of matches across all pages. (optional) 
            var limit = 20;  // int? | Page size, 1-100 (optional)  (default to 20)
            var cursor = "cursor_example";  // string | `next_cursor` from the previous page (optional) 

            try
            {
                // List conversations
                ListConversationsResponse result = apiInstance.ListConversations(inboxId, status, channelType, assigneeId, teamId, tagId, isSpam, createdAfter, createdBefore, updatedAfter, updatedBefore, includeTotal, limit, cursor);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ConversationsApi.ListConversations: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListConversationsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List conversations
    ApiResponse<ListConversationsResponse> response = apiInstance.ListConversationsWithHttpInfo(inboxId, status, channelType, assigneeId, teamId, tagId, isSpam, createdAfter, createdBefore, updatedAfter, updatedBefore, includeTotal, limit, cursor);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ConversationsApi.ListConversationsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **inboxId** | **string** | Only conversations of this inbox (channel) | [optional]  |
| **status** | **string** | Simple &#x60;open&#x60;, &#x60;closed&#x60; or &#x60;snoozed&#x60; (matches every stored status it summarises: open &#x3D; unread, read, active; closed &#x3D; inactive, done, archived), or one exact stored status (&#x60;unread&#x60;, &#x60;read&#x60;, &#x60;active&#x60;, &#x60;inactive&#x60;, &#x60;snoozed&#x60;, &#x60;done&#x60;, &#x60;archived&#x60;, as in &#x60;status_detail&#x60;). | [optional]  |
| **channelType** | **string** |  | [optional]  |
| **assigneeId** | **string** | Assigned agent id, or &#x60;none&#x60; for conversations without an agent | [optional]  |
| **teamId** | **string** | Assigned team id, or &#x60;none&#x60; for conversations without a team | [optional]  |
| **tagId** | **string** | Only conversations with a message carrying this tag | [optional]  |
| **isSpam** | **bool?** | true: only the Spam folder (30-day retention) | [optional]  |
| **createdAfter** | **DateTime?** | Created at or after (ISO-8601) | [optional]  |
| **createdBefore** | **DateTime?** | Created before (ISO-8601) | [optional]  |
| **updatedAfter** | **DateTime?** | Last activity (&#x60;updated_at&#x60;) at or after (ISO-8601); use it to poll for changes | [optional]  |
| **updatedBefore** | **DateTime?** | Last activity before (ISO-8601) | [optional]  |
| **includeTotal** | **bool?** | Set to true when the user asks how many conversations match. The response then includes total_count, the number of matches across all pages. | [optional]  |
| **limit** | **int?** | Page size, 1-100 | [optional] [default to 20] |
| **cursor** | **string** | &#x60;next_cursor&#x60; from the previous page | [optional]  |

### Return type

[**ListConversationsResponse**](ListConversationsResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | List conversations |  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="updateconversation"></a>
# **UpdateConversation**
> UpdateConversationResponse UpdateConversation (string conversationId, UpdateConversationRequest updateConversationRequest = null)

Update a conversation

Change the status (open, closed, snoozed), the assigned agent or the assigned team of a conversation. null unassigns. Assignments apply first (assigning reopens a closed conversation, as in the app), then the status. Same access levels and system messages as the Help Desk.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class UpdateConversationExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new ConversationsApi(config);
            var conversationId = 6650f0c2a1b2c3d4e5f60718;  // string | Conversation id
            var updateConversationRequest = new UpdateConversationRequest(); // UpdateConversationRequest |  (optional) 

            try
            {
                // Update a conversation
                UpdateConversationResponse result = apiInstance.UpdateConversation(conversationId, updateConversationRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ConversationsApi.UpdateConversation: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the UpdateConversationWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update a conversation
    ApiResponse<UpdateConversationResponse> response = apiInstance.UpdateConversationWithHttpInfo(conversationId, updateConversationRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ConversationsApi.UpdateConversationWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **conversationId** | **string** | Conversation id |  |
| **updateConversationRequest** | [**UpdateConversationRequest**](UpdateConversationRequest.md) |  | [optional]  |

### Return type

[**UpdateConversationResponse**](UpdateConversationResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Update a conversation |  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **400** | Malformed request. Codes: &#x60;invalid_json&#x60;, &#x60;invalid_idempotency_key&#x60;. |  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **404** | Not found. Codes: &#x60;route_not_found&#x60;, &#x60;resource_not_found&#x60;, &#x60;inbox_not_found&#x60;, &#x60;conversation_not_found&#x60;, &#x60;message_not_found&#x60;, &#x60;attachment_not_found&#x60;, &#x60;webhook_not_found&#x60;, &#x60;webhook_delivery_not_found&#x60;, &#x60;event_checkpoint_not_found&#x60;, &#x60;domain_not_registered&#x60;. |  * X-Request-Id -  <br>  |
| **409** | Conflict. Codes: &#x60;idempotency_key_reused&#x60;, &#x60;idempotency_request_in_flight&#x60;, &#x60;conflict&#x60;, &#x60;inbox_already_exists&#x60;, &#x60;conversation_in_spam&#x60;, &#x60;webhook_disabled&#x60;, &#x60;webhook_endpoint_limit&#x60;, &#x60;idempotency_outcome_unknown&#x60;, &#x60;domain_already_exists&#x60;. |  * X-Request-Id -  <br>  |
| **413** | Body over 1 MB (14 MB on send routes), or attachments over 9.5 MB. Codes: &#x60;payload_too_large&#x60;, &#x60;attachment_too_large&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

