# ElasticEmail.Inbox.Api.TagsApi

All URIs are relative to *https://api.inbox.elasticemail.com/v1*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**ListTags**](TagsApi.md#listtags) | **GET** /tags | List tags |

<a id="listtags"></a>
# **ListTags**
> ListTagsResponse ListTags (int? limit = null, string cursor = null)

List tags

The active tags of the organization, by name. Use their ids with set_message_tags and the tag_id filters.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class ListTagsExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new TagsApi(config);
            var limit = 20;  // int? | Page size, 1-100 (optional)  (default to 20)
            var cursor = "cursor_example";  // string | `next_cursor` from the previous page (optional) 

            try
            {
                // List tags
                ListTagsResponse result = apiInstance.ListTags(limit, cursor);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling TagsApi.ListTags: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListTagsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List tags
    ApiResponse<ListTagsResponse> response = apiInstance.ListTagsWithHttpInfo(limit, cursor);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling TagsApi.ListTagsWithHttpInfo: " + e.Message);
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

[**ListTagsResponse**](ListTagsResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | List tags |  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

