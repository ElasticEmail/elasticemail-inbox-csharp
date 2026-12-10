# ElasticEmail.Inbox.Model.ConversationStatusChangedEvent

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | Event id; the same on webhooks (&#x60;webhook-id&#x60; header), sockets and the feed. Dedupe on it. | 
**CreatedAt** | **string** | When the event happened (ISO-8601) | 
**OrganizationId** | **string** |  | 
**InboxId** | **string** |  | 
**NextActions** | [**List&lt;NextAction&gt;**](NextAction.md) | Logical next calls, callable ones first | 
**Type** | **string** |  | 
**Data** | [**ConversationStatusChangedEventData**](ConversationStatusChangedEventData.md) |  | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

