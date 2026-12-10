# ElasticEmail.Inbox.Model.DomainDnsRecord

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Purpose** | **string** | &#x60;spf&#x60;: sending authorization, &#x60;dkim&#x60;: signing key, &#x60;mx&#x60;: inbound mail | 
**Type** | **string** |  | 
**Name** | **string** | Fully qualified host, without the trailing dot | 
**Value** | **string** | What to publish; null for DKIM until the key is known | 
**Priority** | **int?** | MX only | 
**Verified** | **bool** | As of the last verification | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

