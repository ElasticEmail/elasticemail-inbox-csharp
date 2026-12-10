# ElasticEmail.Inbox.Model.Problem

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Type** | **string** | &#x60;urn:inbox:problem:&lt;code&gt;&#x60; | 
**Title** | **string** |  | 
**Status** | **int** |  | 
**Detail** | **string** |  | 
**Code** | **string** | Stable machine readable code; never renamed | 
**Instance** | **string** | The request path (or MCP tool) | 
**RequestId** | **string** | Also in the X-Request-Id header; quote it to support | 
**Remedies** | [**List&lt;Remedy&gt;**](Remedy.md) |  | 
**Errors** | [**List&lt;FieldError&gt;**](FieldError.md) | 422 only: every invalid field | [optional] 
**RequiredScope** | **string** | 403 scope_missing only | [optional] 
**ResolverCode** | **string** | Error code of the underlying Inbox operation | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

