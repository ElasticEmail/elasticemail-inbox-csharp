# ElasticEmail.Inbox.Api.SearchApi

All URIs are relative to *https://api.inbox.elasticemail.com/v1*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**SearchMessages**](SearchApi.md#searchmessages) | **POST** /search | Search messages |

<a id="searchmessages"></a>
# **SearchMessages**
> SearchMessagesResponse SearchMessages (SearchMessagesRequest searchMessagesRequest)

Search messages

Full-text search over message text, subject and sender (the Help Desk search index), newest first, with the conversation filters plus a date range. Each hit carries highlight snippets. Internal notes are searched only with include_notes=true. Spam is not searched. Results include inbox_name. To find conversations in a named inbox, omit inbox_id and match inbox_name, then filter with that row's inbox_id.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class SearchMessagesExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new SearchApi(config);
            var searchMessagesRequest = new SearchMessagesRequest(); // SearchMessagesRequest | 

            try
            {
                // Search messages
                SearchMessagesResponse result = apiInstance.SearchMessages(searchMessagesRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SearchApi.SearchMessages: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchMessagesWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search messages
    ApiResponse<SearchMessagesResponse> response = apiInstance.SearchMessagesWithHttpInfo(searchMessagesRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling SearchApi.SearchMessagesWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **searchMessagesRequest** | [**SearchMessagesRequest**](SearchMessagesRequest.md) |  |  |

### Return type

[**SearchMessagesResponse**](SearchMessagesResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Search messages |  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **400** | Malformed request. Codes: &#x60;invalid_json&#x60;, &#x60;invalid_idempotency_key&#x60;. |  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **413** | Body over 1 MB (14 MB on send routes), or attachments over 9.5 MB. Codes: &#x60;payload_too_large&#x60;, &#x60;attachment_too_large&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

