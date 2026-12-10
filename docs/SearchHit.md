# ElasticEmail.Inbox.Model.SearchHit

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**MessageId** | **string** |  | 
**ConversationId** | **string** |  | 
**InboxId** | **string** |  | 
**InboxName** | **string** | Name of the inbox (channel). For email inboxes, the email address. Null if the channel was deleted. | 
**ChannelType** | **string** |  | 
**Direction** | **string** |  | 
**Subject** | **string** | Message subject, else the conversation subject | 
**From** | **string** |  | 
**CreatedAt** | **DateTime** |  | 
**Highlights** | [**List&lt;SearchHitHighlightsInner&gt;**](SearchHitHighlightsInner.md) |  | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

