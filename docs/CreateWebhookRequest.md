# ElasticEmail.Inbox.Model.CreateWebhookRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Url** | **string** | https URL that receives POSTs. It must resolve to a public address; redirects are not followed. | 
**EventTypes** | **List&lt;CreateWebhookRequest.EventTypesEnum&gt;** | Event types to receive. &#x60;message.spam&#x60; is separate from &#x60;message.received&#x60;; &#x60;ping&#x60; always reaches the endpoint. | 
**InboxIds** | **List&lt;string&gt;** | Only events of these inboxes; empty &#x3D; every inbox and organization-level events (keys restricted to inboxes must list some). | [optional] 
**Description** | **string** |  | [optional] 
**Enabled** | **bool** | Defaults to true | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

