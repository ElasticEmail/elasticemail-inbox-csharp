# ElasticEmail.Inbox.Api.MessagesApi

All URIs are relative to *https://api.inbox.elasticemail.com/v1*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**AddNote**](MessagesApi.md#addnote) | **POST** /conversations/{conversation_id}/notes | Add an internal note |
| [**ForwardMessage**](MessagesApi.md#forwardmessage) | **POST** /messages/{message_id}/forward | Forward a message |
| [**GetMessage**](MessagesApi.md#getmessage) | **GET** /messages/{message_id} | Get a message |
| [**GetMessageAttachment**](MessagesApi.md#getmessageattachment) | **GET** /messages/{message_id}/attachments/{attachment_id} | Get a download URL for an attachment |
| [**ListConversationMessages**](MessagesApi.md#listconversationmessages) | **GET** /conversations/{conversation_id}/messages | List the messages of a conversation |
| [**ReplyToMessage**](MessagesApi.md#replytomessage) | **POST** /messages/{message_id}/reply | Reply to a message |
| [**SendEmail**](MessagesApi.md#sendemail) | **POST** /inboxes/{inbox_id}/messages | Send a new e-mail |
| [**SetMessageTags**](MessagesApi.md#setmessagetags) | **PUT** /messages/{message_id}/tags | Set the tags of a message |

<a id="addnote"></a>
# **AddNote**
> AddNoteResponse AddNote (string conversationId, string idempotencyKey = null, AddNoteRequest addNoteRequest = null)

Add an internal note

Add an internal note to a conversation. Notes are visible to teammates only and are never e-mailed.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class AddNoteExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new MessagesApi(config);
            var conversationId = 6650f0c2a1b2c3d4e5f60719;  // string | Conversation id
            var idempotencyKey = "idempotencyKey_example";  // string | Client-generated key (1-128 of A-Z a-z 0-9 _ -). A retry with the same key and body within 24 h returns the stored response with `Idempotent-Replay: true`; the same key with a different body is a 409 `idempotency_key_reused`. (optional) 
            var addNoteRequest = new AddNoteRequest(); // AddNoteRequest |  (optional) 

            try
            {
                // Add an internal note
                AddNoteResponse result = apiInstance.AddNote(conversationId, idempotencyKey, addNoteRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling MessagesApi.AddNote: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the AddNoteWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Add an internal note
    ApiResponse<AddNoteResponse> response = apiInstance.AddNoteWithHttpInfo(conversationId, idempotencyKey, addNoteRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling MessagesApi.AddNoteWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **conversationId** | **string** | Conversation id |  |
| **idempotencyKey** | **string** | Client-generated key (1-128 of A-Z a-z 0-9 _ -). A retry with the same key and body within 24 h returns the stored response with &#x60;Idempotent-Replay: true&#x60;; the same key with a different body is a 409 &#x60;idempotency_key_reused&#x60;. | [optional]  |
| **addNoteRequest** | [**AddNoteRequest**](AddNoteRequest.md) |  | [optional]  |

### Return type

[**AddNoteResponse**](AddNoteResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Add an internal note |  * Idempotent-Replay -  <br>  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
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

<a id="forwardmessage"></a>
# **ForwardMessage**
> ForwardMessageResponse ForwardMessage (string messageId, ForwardMessageRequest forwardMessageRequest, string idempotencyKey = null)

Forward a message

Forward an e-mail to new recipients from the inbox of its conversation, as a new conversation (so their answers do not land in the original one). The body is your optional comment followed by the quoted original; the original attachments are attached again unless `include_attachments` is false. Same delivery semantics as send_email.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class ForwardMessageExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new MessagesApi(config);
            var messageId = 6650f0c2a1b2c3d4e5f60720;  // string | Message id
            var forwardMessageRequest = new ForwardMessageRequest(); // ForwardMessageRequest | 
            var idempotencyKey = "idempotencyKey_example";  // string | Client-generated key (1-128 of A-Z a-z 0-9 _ -). A retry with the same key and body within 24 h returns the stored response with `Idempotent-Replay: true`; the same key with a different body is a 409 `idempotency_key_reused`. (optional) 

            try
            {
                // Forward a message
                ForwardMessageResponse result = apiInstance.ForwardMessage(messageId, forwardMessageRequest, idempotencyKey);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling MessagesApi.ForwardMessage: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ForwardMessageWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Forward a message
    ApiResponse<ForwardMessageResponse> response = apiInstance.ForwardMessageWithHttpInfo(messageId, forwardMessageRequest, idempotencyKey);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling MessagesApi.ForwardMessageWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **messageId** | **string** | Message id |  |
| **forwardMessageRequest** | [**ForwardMessageRequest**](ForwardMessageRequest.md) |  |  |
| **idempotencyKey** | **string** | Client-generated key (1-128 of A-Z a-z 0-9 _ -). A retry with the same key and body within 24 h returns the stored response with &#x60;Idempotent-Replay: true&#x60;; the same key with a different body is a 409 &#x60;idempotency_key_reused&#x60;. | [optional]  |

### Return type

[**ForwardMessageResponse**](ForwardMessageResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Forward a message |  * Idempotent-Replay -  <br>  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **400** | Malformed request. Codes: &#x60;invalid_json&#x60;, &#x60;invalid_idempotency_key&#x60;. |  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **404** | Not found. Codes: &#x60;route_not_found&#x60;, &#x60;resource_not_found&#x60;, &#x60;inbox_not_found&#x60;, &#x60;conversation_not_found&#x60;, &#x60;message_not_found&#x60;, &#x60;attachment_not_found&#x60;, &#x60;webhook_not_found&#x60;, &#x60;webhook_delivery_not_found&#x60;, &#x60;event_checkpoint_not_found&#x60;, &#x60;domain_not_registered&#x60;. |  * X-Request-Id -  <br>  |
| **409** | Conflict. Codes: &#x60;idempotency_key_reused&#x60;, &#x60;idempotency_request_in_flight&#x60;, &#x60;conflict&#x60;, &#x60;inbox_already_exists&#x60;, &#x60;conversation_in_spam&#x60;, &#x60;webhook_disabled&#x60;, &#x60;webhook_endpoint_limit&#x60;, &#x60;idempotency_outcome_unknown&#x60;, &#x60;domain_already_exists&#x60;. |  * X-Request-Id -  <br>  |
| **413** | Body over 1 MB (14 MB on send routes), or attachments over 9.5 MB. Codes: &#x60;payload_too_large&#x60;, &#x60;attachment_too_large&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |
| **502** | The e-mail provider refused the message. Codes: &#x60;send_failed&#x60;, &#x60;send_outcome_unknown&#x60;, &#x60;domain_provider_error&#x60;. |  * X-Request-Id -  <br>  |
| **503** | Temporarily unavailable. Codes: &#x60;operation_timeout&#x60;, &#x60;idempotency_unavailable&#x60;, &#x60;webhook_secret_storage_unavailable&#x60;, &#x60;key_check_unavailable&#x60;, &#x60;webhook_redelivery_unavailable&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getmessage"></a>
# **GetMessage**
> GetMessageResponse GetMessage (string messageId, bool? includeNotes = null)

Get a message

Read one message by id, with headers, delivery status, SPF/DKIM/DMARC, attachment metadata and tags. An internal note is only returned with include_notes=true.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class GetMessageExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new MessagesApi(config);
            var messageId = 6650f0c2a1b2c3d4e5f60718;  // string | Message id
            var includeNotes = true;  // bool? | Also return internal notes (never sent to the customer). Needs the conversations:read scope in addition to messages:read. (optional) 

            try
            {
                // Get a message
                GetMessageResponse result = apiInstance.GetMessage(messageId, includeNotes);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling MessagesApi.GetMessage: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetMessageWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get a message
    ApiResponse<GetMessageResponse> response = apiInstance.GetMessageWithHttpInfo(messageId, includeNotes);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling MessagesApi.GetMessageWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **messageId** | **string** | Message id |  |
| **includeNotes** | **bool?** | Also return internal notes (never sent to the customer). Needs the conversations:read scope in addition to messages:read. | [optional]  |

### Return type

[**GetMessageResponse**](GetMessageResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Get a message |  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **404** | Not found. Codes: &#x60;route_not_found&#x60;, &#x60;resource_not_found&#x60;, &#x60;inbox_not_found&#x60;, &#x60;conversation_not_found&#x60;, &#x60;message_not_found&#x60;, &#x60;attachment_not_found&#x60;, &#x60;webhook_not_found&#x60;, &#x60;webhook_delivery_not_found&#x60;, &#x60;event_checkpoint_not_found&#x60;, &#x60;domain_not_registered&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getmessageattachment"></a>
# **GetMessageAttachment**
> GetMessageAttachmentResponse GetMessageAttachment (string messageId, string attachmentId, bool? includeNotes = null)

Get a download URL for an attachment

Returns the attachment metadata and a signed download URL valid for 5 minutes. The URL needs no API key; fetch it right away and request a new one when it expires. Attachments of internal notes need include_notes=true.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class GetMessageAttachmentExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new MessagesApi(config);
            var messageId = 6650f0c2a1b2c3d4e5f60718;  // string | Message id
            var attachmentId = 6650f0c2a1b2c3d4e5f60718;  // string | Attachment id
            var includeNotes = true;  // bool? | Also return internal notes (never sent to the customer). Needs the conversations:read scope in addition to messages:read. (optional) 

            try
            {
                // Get a download URL for an attachment
                GetMessageAttachmentResponse result = apiInstance.GetMessageAttachment(messageId, attachmentId, includeNotes);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling MessagesApi.GetMessageAttachment: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetMessageAttachmentWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get a download URL for an attachment
    ApiResponse<GetMessageAttachmentResponse> response = apiInstance.GetMessageAttachmentWithHttpInfo(messageId, attachmentId, includeNotes);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling MessagesApi.GetMessageAttachmentWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **messageId** | **string** | Message id |  |
| **attachmentId** | **string** | Attachment id |  |
| **includeNotes** | **bool?** | Also return internal notes (never sent to the customer). Needs the conversations:read scope in addition to messages:read. | [optional]  |

### Return type

[**GetMessageAttachmentResponse**](GetMessageAttachmentResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Get a download URL for an attachment |  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **404** | Not found. Codes: &#x60;route_not_found&#x60;, &#x60;resource_not_found&#x60;, &#x60;inbox_not_found&#x60;, &#x60;conversation_not_found&#x60;, &#x60;message_not_found&#x60;, &#x60;attachment_not_found&#x60;, &#x60;webhook_not_found&#x60;, &#x60;webhook_delivery_not_found&#x60;, &#x60;event_checkpoint_not_found&#x60;, &#x60;domain_not_registered&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="listconversationmessages"></a>
# **ListConversationMessages**
> ListConversationMessagesResponse ListConversationMessages (string conversationId, bool? includeNotes = null, int? limit = null, string cursor = null)

List the messages of a conversation

Messages of one conversation, newest first: sender and recipients, subject, text and HTML, delivery status, SPF/DKIM/DMARC, attachment metadata and tags. Internal notes are left out unless include_notes=true.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class ListConversationMessagesExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new MessagesApi(config);
            var conversationId = 6650f0c2a1b2c3d4e5f60718;  // string | Conversation id
            var includeNotes = true;  // bool? | Also return internal notes (never sent to the customer). Needs the conversations:read scope in addition to messages:read. (optional) 
            var limit = 20;  // int? | Page size, 1-100 (optional)  (default to 20)
            var cursor = "cursor_example";  // string | `next_cursor` from the previous page (optional) 

            try
            {
                // List the messages of a conversation
                ListConversationMessagesResponse result = apiInstance.ListConversationMessages(conversationId, includeNotes, limit, cursor);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling MessagesApi.ListConversationMessages: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListConversationMessagesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List the messages of a conversation
    ApiResponse<ListConversationMessagesResponse> response = apiInstance.ListConversationMessagesWithHttpInfo(conversationId, includeNotes, limit, cursor);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling MessagesApi.ListConversationMessagesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **conversationId** | **string** | Conversation id |  |
| **includeNotes** | **bool?** | Also return internal notes (never sent to the customer). Needs the conversations:read scope in addition to messages:read. | [optional]  |
| **limit** | **int?** | Page size, 1-100 | [optional] [default to 20] |
| **cursor** | **string** | &#x60;next_cursor&#x60; from the previous page | [optional]  |

### Return type

[**ListConversationMessagesResponse**](ListConversationMessagesResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | List the messages of a conversation |  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **404** | Not found. Codes: &#x60;route_not_found&#x60;, &#x60;resource_not_found&#x60;, &#x60;inbox_not_found&#x60;, &#x60;conversation_not_found&#x60;, &#x60;message_not_found&#x60;, &#x60;attachment_not_found&#x60;, &#x60;webhook_not_found&#x60;, &#x60;webhook_delivery_not_found&#x60;, &#x60;event_checkpoint_not_found&#x60;, &#x60;domain_not_registered&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="replytomessage"></a>
# **ReplyToMessage**
> ReplyToMessageResponse ReplyToMessage (string messageId, string idempotencyKey = null, ReplyToMessageRequest replyToMessageRequest = null)

Reply to a message

Answer an e-mail in its conversation, threaded on that message. `reply_all: false` (default) writes only to the sender (Reply-To, else From). `reply_all: true` is the app’s reply: the sender on To and the other original To/Cc recipients on Cc, without the inbox’s own addresses. `cc` replaces the computed Cc; the original Bcc is never copied. Replying to a sent message follows up with its recipients. Same delivery semantics as send_email.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class ReplyToMessageExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new MessagesApi(config);
            var messageId = 6650f0c2a1b2c3d4e5f60720;  // string | Message id
            var idempotencyKey = "idempotencyKey_example";  // string | Client-generated key (1-128 of A-Z a-z 0-9 _ -). A retry with the same key and body within 24 h returns the stored response with `Idempotent-Replay: true`; the same key with a different body is a 409 `idempotency_key_reused`. (optional) 
            var replyToMessageRequest = new ReplyToMessageRequest(); // ReplyToMessageRequest |  (optional) 

            try
            {
                // Reply to a message
                ReplyToMessageResponse result = apiInstance.ReplyToMessage(messageId, idempotencyKey, replyToMessageRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling MessagesApi.ReplyToMessage: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ReplyToMessageWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Reply to a message
    ApiResponse<ReplyToMessageResponse> response = apiInstance.ReplyToMessageWithHttpInfo(messageId, idempotencyKey, replyToMessageRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling MessagesApi.ReplyToMessageWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **messageId** | **string** | Message id |  |
| **idempotencyKey** | **string** | Client-generated key (1-128 of A-Z a-z 0-9 _ -). A retry with the same key and body within 24 h returns the stored response with &#x60;Idempotent-Replay: true&#x60;; the same key with a different body is a 409 &#x60;idempotency_key_reused&#x60;. | [optional]  |
| **replyToMessageRequest** | [**ReplyToMessageRequest**](ReplyToMessageRequest.md) |  | [optional]  |

### Return type

[**ReplyToMessageResponse**](ReplyToMessageResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Reply to a message |  * Idempotent-Replay -  <br>  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **400** | Malformed request. Codes: &#x60;invalid_json&#x60;, &#x60;invalid_idempotency_key&#x60;. |  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **404** | Not found. Codes: &#x60;route_not_found&#x60;, &#x60;resource_not_found&#x60;, &#x60;inbox_not_found&#x60;, &#x60;conversation_not_found&#x60;, &#x60;message_not_found&#x60;, &#x60;attachment_not_found&#x60;, &#x60;webhook_not_found&#x60;, &#x60;webhook_delivery_not_found&#x60;, &#x60;event_checkpoint_not_found&#x60;, &#x60;domain_not_registered&#x60;. |  * X-Request-Id -  <br>  |
| **409** | Conflict. Codes: &#x60;idempotency_key_reused&#x60;, &#x60;idempotency_request_in_flight&#x60;, &#x60;conflict&#x60;, &#x60;inbox_already_exists&#x60;, &#x60;conversation_in_spam&#x60;, &#x60;webhook_disabled&#x60;, &#x60;webhook_endpoint_limit&#x60;, &#x60;idempotency_outcome_unknown&#x60;, &#x60;domain_already_exists&#x60;. |  * X-Request-Id -  <br>  |
| **413** | Body over 1 MB (14 MB on send routes), or attachments over 9.5 MB. Codes: &#x60;payload_too_large&#x60;, &#x60;attachment_too_large&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |
| **502** | The e-mail provider refused the message. Codes: &#x60;send_failed&#x60;, &#x60;send_outcome_unknown&#x60;, &#x60;domain_provider_error&#x60;. |  * X-Request-Id -  <br>  |
| **503** | Temporarily unavailable. Codes: &#x60;operation_timeout&#x60;, &#x60;idempotency_unavailable&#x60;, &#x60;webhook_secret_storage_unavailable&#x60;, &#x60;key_check_unavailable&#x60;, &#x60;webhook_redelivery_unavailable&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="sendemail"></a>
# **SendEmail**
> SendEmailResponse SendEmail (string inboxId, SendEmailRequest sendEmailRequest, string idempotencyKey = null)

Send a new e-mail

Start a new conversation in an inbox with an outbound e-mail, sent through Elastic Email from the inbox address (see `from` in the response). Up to 50 recipients across to, cc and bcc. The call returns once the provider accepted the message (`status: sending`); a refused send stores nothing and answers `send_failed`, so retrying with the same Idempotency-Key is safe. When the provider gives no definite answer the message is kept and the call answers `send_outcome_unknown` with its id (`status_recorded` says whether it could be marked status error; when false, read it with get_message); the Idempotency-Key then stays used (`idempotency_outcome_unknown`), so check the message before sending again with a new key.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class SendEmailExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new MessagesApi(config);
            var inboxId = 6650f0c2a1b2c3d4e5f60718;  // string | Inbox id
            var sendEmailRequest = new SendEmailRequest(); // SendEmailRequest | 
            var idempotencyKey = "idempotencyKey_example";  // string | Client-generated key (1-128 of A-Z a-z 0-9 _ -). A retry with the same key and body within 24 h returns the stored response with `Idempotent-Replay: true`; the same key with a different body is a 409 `idempotency_key_reused`. (optional) 

            try
            {
                // Send a new e-mail
                SendEmailResponse result = apiInstance.SendEmail(inboxId, sendEmailRequest, idempotencyKey);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling MessagesApi.SendEmail: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SendEmailWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Send a new e-mail
    ApiResponse<SendEmailResponse> response = apiInstance.SendEmailWithHttpInfo(inboxId, sendEmailRequest, idempotencyKey);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling MessagesApi.SendEmailWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **inboxId** | **string** | Inbox id |  |
| **sendEmailRequest** | [**SendEmailRequest**](SendEmailRequest.md) |  |  |
| **idempotencyKey** | **string** | Client-generated key (1-128 of A-Z a-z 0-9 _ -). A retry with the same key and body within 24 h returns the stored response with &#x60;Idempotent-Replay: true&#x60;; the same key with a different body is a 409 &#x60;idempotency_key_reused&#x60;. | [optional]  |

### Return type

[**SendEmailResponse**](SendEmailResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Send a new e-mail |  * Idempotent-Replay -  <br>  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **400** | Malformed request. Codes: &#x60;invalid_json&#x60;, &#x60;invalid_idempotency_key&#x60;. |  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **404** | Not found. Codes: &#x60;route_not_found&#x60;, &#x60;resource_not_found&#x60;, &#x60;inbox_not_found&#x60;, &#x60;conversation_not_found&#x60;, &#x60;message_not_found&#x60;, &#x60;attachment_not_found&#x60;, &#x60;webhook_not_found&#x60;, &#x60;webhook_delivery_not_found&#x60;, &#x60;event_checkpoint_not_found&#x60;, &#x60;domain_not_registered&#x60;. |  * X-Request-Id -  <br>  |
| **409** | Conflict. Codes: &#x60;idempotency_key_reused&#x60;, &#x60;idempotency_request_in_flight&#x60;, &#x60;conflict&#x60;, &#x60;inbox_already_exists&#x60;, &#x60;conversation_in_spam&#x60;, &#x60;webhook_disabled&#x60;, &#x60;webhook_endpoint_limit&#x60;, &#x60;idempotency_outcome_unknown&#x60;, &#x60;domain_already_exists&#x60;. |  * X-Request-Id -  <br>  |
| **413** | Body over 1 MB (14 MB on send routes), or attachments over 9.5 MB. Codes: &#x60;payload_too_large&#x60;, &#x60;attachment_too_large&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |
| **502** | The e-mail provider refused the message. Codes: &#x60;send_failed&#x60;, &#x60;send_outcome_unknown&#x60;, &#x60;domain_provider_error&#x60;. |  * X-Request-Id -  <br>  |
| **503** | Temporarily unavailable. Codes: &#x60;operation_timeout&#x60;, &#x60;idempotency_unavailable&#x60;, &#x60;webhook_secret_storage_unavailable&#x60;, &#x60;key_check_unavailable&#x60;, &#x60;webhook_redelivery_unavailable&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="setmessagetags"></a>
# **SetMessageTags**
> SetMessageTagsResponse SetMessageTags (string messageId, SetMessageTagsRequest setMessageTagsRequest)

Set the tags of a message

Replace the active tags of a message with tag_ids (an empty list removes them all). Archived tags already on the message are kept. Tags cannot be added in Spam. The list is written in one atomic step, so concurrent calls never mix (the last one wins). Same access levels, counters and events as tagging in the app.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class SetMessageTagsExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new MessagesApi(config);
            var messageId = 6650f0c2a1b2c3d4e5f60718;  // string | Message id
            var setMessageTagsRequest = new SetMessageTagsRequest(); // SetMessageTagsRequest | 

            try
            {
                // Set the tags of a message
                SetMessageTagsResponse result = apiInstance.SetMessageTags(messageId, setMessageTagsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling MessagesApi.SetMessageTags: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SetMessageTagsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Set the tags of a message
    ApiResponse<SetMessageTagsResponse> response = apiInstance.SetMessageTagsWithHttpInfo(messageId, setMessageTagsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling MessagesApi.SetMessageTagsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **messageId** | **string** | Message id |  |
| **setMessageTagsRequest** | [**SetMessageTagsRequest**](SetMessageTagsRequest.md) |  |  |

### Return type

[**SetMessageTagsResponse**](SetMessageTagsResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Set the tags of a message |  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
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

