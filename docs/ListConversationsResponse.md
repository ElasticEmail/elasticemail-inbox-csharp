# ElasticEmail.Inbox.Model.ListConversationsResponse

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Data** | [**List&lt;Conversation&gt;**](Conversation.md) |  | 
**NextCursor** | **string** | Pass as &#x60;cursor&#x60; to read the next page; null at the end | 
**HasMore** | **bool** |  | 
**TotalCount** | **int** | Present only when include_total is true. | [optional] 
**NextActions** | [**List&lt;NextAction&gt;**](NextAction.md) | Logical next calls, callable ones first | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

