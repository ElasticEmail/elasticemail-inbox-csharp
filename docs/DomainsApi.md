# ElasticEmail.Inbox.Api.DomainsApi

All URIs are relative to *https://api.inbox.elasticemail.com/v1*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**CreateDomain**](DomainsApi.md#createdomain) | **POST** /domains | Add a domain |
| [**DeleteDomain**](DomainsApi.md#deletedomain) | **DELETE** /domains/{domain} | Delete a domain |
| [**GetDomain**](DomainsApi.md#getdomain) | **GET** /domains/{domain} | Get a domain |
| [**GetDomainConnect**](DomainsApi.md#getdomainconnect) | **GET** /domains/{domain}/domain-connect | Get a Domain Connect link for a domain |
| [**GetDomainZoneFile**](DomainsApi.md#getdomainzonefile) | **GET** /domains/{domain}/zone-file | Get the zone file of a domain |
| [**ListDomains**](DomainsApi.md#listdomains) | **GET** /domains | List domains |
| [**VerifyDomain**](DomainsApi.md#verifydomain) | **POST** /domains/{domain}/verify | Verify a domain |

<a id="createdomain"></a>
# **CreateDomain**
> CreateDomainResponse CreateDomain (CreateDomainRequest createDomainRequest, string idempotencyKey = null)

Add a domain

Add a custom e-mail domain, the same as Settings → Domains: it is registered at Elastic Email and starts `pending`. Publish its `dns_records` (or the zone file, or the Domain Connect link), then verify it. The name is trimmed and lower-cased and one trailing dot is dropped (`Acme.com.` → `acme.com`), as in every `{domain}` path. A domain can belong to one organization only. Needs the Modify domains access level.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class CreateDomainExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new DomainsApi(config);
            var createDomainRequest = new CreateDomainRequest(); // CreateDomainRequest | 
            var idempotencyKey = "idempotencyKey_example";  // string | Client-generated key (1-128 of A-Z a-z 0-9 _ -). A retry with the same key and body within 24 h returns the stored response with `Idempotent-Replay: true`; the same key with a different body is a 409 `idempotency_key_reused`. (optional) 

            try
            {
                // Add a domain
                CreateDomainResponse result = apiInstance.CreateDomain(createDomainRequest, idempotencyKey);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DomainsApi.CreateDomain: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreateDomainWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Add a domain
    ApiResponse<CreateDomainResponse> response = apiInstance.CreateDomainWithHttpInfo(createDomainRequest, idempotencyKey);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DomainsApi.CreateDomainWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **createDomainRequest** | [**CreateDomainRequest**](CreateDomainRequest.md) |  |  |
| **idempotencyKey** | **string** | Client-generated key (1-128 of A-Z a-z 0-9 _ -). A retry with the same key and body within 24 h returns the stored response with &#x60;Idempotent-Replay: true&#x60;; the same key with a different body is a 409 &#x60;idempotency_key_reused&#x60;. | [optional]  |

### Return type

[**CreateDomainResponse**](CreateDomainResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Add a domain |  * Idempotent-Replay -  <br>  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **400** | Malformed request. Codes: &#x60;invalid_json&#x60;, &#x60;invalid_idempotency_key&#x60;. |  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **409** | Conflict. Codes: &#x60;idempotency_key_reused&#x60;, &#x60;idempotency_request_in_flight&#x60;, &#x60;conflict&#x60;, &#x60;inbox_already_exists&#x60;, &#x60;conversation_in_spam&#x60;, &#x60;webhook_disabled&#x60;, &#x60;webhook_endpoint_limit&#x60;, &#x60;idempotency_outcome_unknown&#x60;, &#x60;domain_already_exists&#x60;. |  * X-Request-Id -  <br>  |
| **413** | Body over 1 MB (14 MB on send routes), or attachments over 9.5 MB. Codes: &#x60;payload_too_large&#x60;, &#x60;attachment_too_large&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |
| **502** | The e-mail provider refused the message. Codes: &#x60;send_failed&#x60;, &#x60;send_outcome_unknown&#x60;, &#x60;domain_provider_error&#x60;. |  * X-Request-Id -  <br>  |
| **503** | Temporarily unavailable. Codes: &#x60;operation_timeout&#x60;, &#x60;idempotency_unavailable&#x60;, &#x60;webhook_secret_storage_unavailable&#x60;, &#x60;key_check_unavailable&#x60;, &#x60;webhook_redelivery_unavailable&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="deletedomain"></a>
# **DeleteDomain**
> DeleteDomainResponse DeleteDomain (string domain)

Delete a domain

Delete a domain the same way Settings does: every inbox on it is deleted with its conversations, and Inbox also tries to remove the domain at Elastic Email (best effort: if that fails the domain is still deleted in Inbox). This cannot be undone. Needs the Modify domains access level.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class DeleteDomainExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new DomainsApi(config);
            var domain = acme.com;  // string | Domain name, e.g. `acme.com`

            try
            {
                // Delete a domain
                DeleteDomainResponse result = apiInstance.DeleteDomain(domain);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DomainsApi.DeleteDomain: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteDomainWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a domain
    ApiResponse<DeleteDomainResponse> response = apiInstance.DeleteDomainWithHttpInfo(domain);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DomainsApi.DeleteDomainWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **domain** | **string** | Domain name, e.g. &#x60;acme.com&#x60; |  |

### Return type

[**DeleteDomainResponse**](DeleteDomainResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Delete a domain |  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **404** | Not found. Codes: &#x60;route_not_found&#x60;, &#x60;resource_not_found&#x60;, &#x60;inbox_not_found&#x60;, &#x60;conversation_not_found&#x60;, &#x60;message_not_found&#x60;, &#x60;attachment_not_found&#x60;, &#x60;webhook_not_found&#x60;, &#x60;webhook_delivery_not_found&#x60;, &#x60;event_checkpoint_not_found&#x60;, &#x60;domain_not_registered&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getdomain"></a>
# **GetDomain**
> GetDomainResponse GetDomain (string domain)

Get a domain

Read one domain of the organization by name: its verification status and the DNS records to publish. Needs the View domains access level.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class GetDomainExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new DomainsApi(config);
            var domain = acme.com;  // string | Domain name, e.g. `acme.com`

            try
            {
                // Get a domain
                GetDomainResponse result = apiInstance.GetDomain(domain);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DomainsApi.GetDomain: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetDomainWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get a domain
    ApiResponse<GetDomainResponse> response = apiInstance.GetDomainWithHttpInfo(domain);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DomainsApi.GetDomainWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **domain** | **string** | Domain name, e.g. &#x60;acme.com&#x60; |  |

### Return type

[**GetDomainResponse**](GetDomainResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Get a domain |  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **404** | Not found. Codes: &#x60;route_not_found&#x60;, &#x60;resource_not_found&#x60;, &#x60;inbox_not_found&#x60;, &#x60;conversation_not_found&#x60;, &#x60;message_not_found&#x60;, &#x60;attachment_not_found&#x60;, &#x60;webhook_not_found&#x60;, &#x60;webhook_delivery_not_found&#x60;, &#x60;event_checkpoint_not_found&#x60;, &#x60;domain_not_registered&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getdomainconnect"></a>
# **GetDomainConnect**
> GetDomainConnectResponse GetDomainConnect (string domain)

Get a Domain Connect link for a domain

Looks up the domain's DNS provider (Domain Connect discovery) and, when it supports Inbox's template, answers a signed link that publishes the domain's DNS records there after the user approves it. Never fails because of the provider: `supported: false` with a `reason` instead. Needs the Modify domains access level.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class GetDomainConnectExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new DomainsApi(config);
            var domain = acme.com;  // string | Domain name, e.g. `acme.com`

            try
            {
                // Get a Domain Connect link for a domain
                GetDomainConnectResponse result = apiInstance.GetDomainConnect(domain);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DomainsApi.GetDomainConnect: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetDomainConnectWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get a Domain Connect link for a domain
    ApiResponse<GetDomainConnectResponse> response = apiInstance.GetDomainConnectWithHttpInfo(domain);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DomainsApi.GetDomainConnectWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **domain** | **string** | Domain name, e.g. &#x60;acme.com&#x60; |  |

### Return type

[**GetDomainConnectResponse**](GetDomainConnectResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Get a Domain Connect link for a domain |  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **404** | Not found. Codes: &#x60;route_not_found&#x60;, &#x60;resource_not_found&#x60;, &#x60;inbox_not_found&#x60;, &#x60;conversation_not_found&#x60;, &#x60;message_not_found&#x60;, &#x60;attachment_not_found&#x60;, &#x60;webhook_not_found&#x60;, &#x60;webhook_delivery_not_found&#x60;, &#x60;event_checkpoint_not_found&#x60;, &#x60;domain_not_registered&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getdomainzonefile"></a>
# **GetDomainZoneFile**
> string GetDomainZoneFile (string domain)

Get the zone file of a domain

The DNS records the domain needs as a BIND zone-file snippet, to import at the DNS provider. REST answers `text/plain` (download it with curl -OJ); the MCP tool answers JSON with the text in `zone_file`. Names are fully qualified with a trailing dot, so no `$ORIGIN` is needed; TXT values are quoted and split into 255-byte strings. Needs the View domains access level.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class GetDomainZoneFileExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new DomainsApi(config);
            var domain = acme.com;  // string | Domain name, e.g. `acme.com`

            try
            {
                // Get the zone file of a domain
                string result = apiInstance.GetDomainZoneFile(domain);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DomainsApi.GetDomainZoneFile: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetDomainZoneFileWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get the zone file of a domain
    ApiResponse<string> response = apiInstance.GetDomainZoneFileWithHttpInfo(domain);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DomainsApi.GetDomainZoneFileWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **domain** | **string** | Domain name, e.g. &#x60;acme.com&#x60; |  |

### Return type

**string**

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: text/plain, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Get the zone file of a domain |  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **404** | Not found. Codes: &#x60;route_not_found&#x60;, &#x60;resource_not_found&#x60;, &#x60;inbox_not_found&#x60;, &#x60;conversation_not_found&#x60;, &#x60;message_not_found&#x60;, &#x60;attachment_not_found&#x60;, &#x60;webhook_not_found&#x60;, &#x60;webhook_delivery_not_found&#x60;, &#x60;event_checkpoint_not_found&#x60;, &#x60;domain_not_registered&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="listdomains"></a>
# **ListDomains**
> ListDomainsResponse ListDomains (string status = null, int? limit = null, string cursor = null)

List domains

List the custom e-mail domains of the organization (Settings → Domains), newest first, with the DNS records each one needs. Needs the View domains access level.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class ListDomainsExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new DomainsApi(config);
            var status = "pending";  // string | Only domains in this status (optional) 
            var limit = 20;  // int? | Page size, 1-100 (optional)  (default to 20)
            var cursor = "cursor_example";  // string | `next_cursor` from the previous page (optional) 

            try
            {
                // List domains
                ListDomainsResponse result = apiInstance.ListDomains(status, limit, cursor);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DomainsApi.ListDomains: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListDomainsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List domains
    ApiResponse<ListDomainsResponse> response = apiInstance.ListDomainsWithHttpInfo(status, limit, cursor);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DomainsApi.ListDomainsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **status** | **string** | Only domains in this status | [optional]  |
| **limit** | **int?** | Page size, 1-100 | [optional] [default to 20] |
| **cursor** | **string** | &#x60;next_cursor&#x60; from the previous page | [optional]  |

### Return type

[**ListDomainsResponse**](ListDomainsResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | List domains |  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
| **401** | Missing or unusable API key. Codes: &#x60;api_key_missing&#x60;, &#x60;api_key_invalid&#x60;, &#x60;api_key_owner_inactive&#x60;. |  * X-Request-Id -  <br>  |
| **403** | Key or user not allowed. Codes: &#x60;organization_inactive&#x60;, &#x60;scope_missing&#x60;, &#x60;inbox_not_in_key_scope&#x60;, &#x60;inbox_scope_unsupported&#x60;, &#x60;access_denied&#x60;, &#x60;download_url_invalid&#x60;. |  * X-Request-Id -  <br>  |
| **422** | Invalid input. Codes: &#x60;validation_failed&#x60;, &#x60;operation_failed&#x60;, &#x60;domain_not_found&#x60;, &#x60;domain_not_verified&#x60;, &#x60;tag_not_found&#x60;, &#x60;inbox_not_verified&#x60;, &#x60;recipient_limit_exceeded&#x60;, &#x60;attachment_rejected&#x60;, &#x60;invalid_header&#x60;, &#x60;message_not_repliable&#x60;, &#x60;sender_blocked&#x60;. |  * X-Request-Id -  <br>  |
| **429** | Too many requests. Codes: &#x60;rate_limited&#x60;, &#x60;auth_blocked&#x60;, &#x60;quota_exceeded&#x60;, &#x60;too_many_concurrent_requests&#x60;, &#x60;too_many_held_polls&#x60;. |  * Retry-After -  <br>  * X-Request-Id -  <br>  |
| **500** | Server error. Codes: &#x60;internal_error&#x60;. |  * X-Request-Id -  <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="verifydomain"></a>
# **VerifyDomain**
> VerifyDomainResponse VerifyDomain (string domain, string idempotencyKey = null, Object body = null)

Verify a domain

Check the DNS records of a domain now, the same as the Verify button in Settings → Domains. Answers the domain with its new `status` (`verified`, or `failed` with `verified: false` on the records still missing). DNS changes can take a while to propagate; retry later rather than in a loop. Needs the Modify domains access level.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Inbox.Api;
using ElasticEmail.Inbox.Client;
using ElasticEmail.Inbox.Model;

namespace Example
{
    public class VerifyDomainExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.inbox.elasticemail.com/v1";
            // Configure Bearer token for authorization: ApiKeyBearer
            config.AccessToken = "YOUR_BEARER_TOKEN";

            var apiInstance = new DomainsApi(config);
            var domain = acme.com;  // string | Domain name, e.g. `acme.com`
            var idempotencyKey = "idempotencyKey_example";  // string | Client-generated key (1-128 of A-Z a-z 0-9 _ -). A retry with the same key and body within 24 h returns the stored response with `Idempotent-Replay: true`; the same key with a different body is a 409 `idempotency_key_reused`. (optional) 
            var body = null;  // Object |  (optional) 

            try
            {
                // Verify a domain
                VerifyDomainResponse result = apiInstance.VerifyDomain(domain, idempotencyKey, body);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DomainsApi.VerifyDomain: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the VerifyDomainWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Verify a domain
    ApiResponse<VerifyDomainResponse> response = apiInstance.VerifyDomainWithHttpInfo(domain, idempotencyKey, body);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DomainsApi.VerifyDomainWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **domain** | **string** | Domain name, e.g. &#x60;acme.com&#x60; |  |
| **idempotencyKey** | **string** | Client-generated key (1-128 of A-Z a-z 0-9 _ -). A retry with the same key and body within 24 h returns the stored response with &#x60;Idempotent-Replay: true&#x60;; the same key with a different body is a 409 &#x60;idempotency_key_reused&#x60;. | [optional]  |
| **body** | **Object** |  | [optional]  |

### Return type

[**VerifyDomainResponse**](VerifyDomainResponse.md)

### Authorization

[ApiKeyBearer](../README.md#ApiKeyBearer)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Verify a domain |  * Idempotent-Replay -  <br>  * RateLimit-Limit -  <br>  * RateLimit-Remaining -  <br>  * RateLimit-Reset -  <br>  * X-Request-Id -  <br>  |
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

