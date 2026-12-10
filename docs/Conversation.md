# ElasticEmail.Inbox.Model.Conversation

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | Conversation id | 
**InboxId** | **string** | The inbox (channel) the conversation belongs to: an email inbox, a live chat or an SMS number | 
**InboxName** | **string** | Name of the inbox (channel). For email inboxes, the email address. Null if the channel was deleted. | [optional] 
**ChannelType** | **string** |  | 
**Subject** | **string** |  | 
**Status** | **string** | &#x60;open&#x60;, &#x60;closed&#x60; or &#x60;snoozed&#x60; (see snoozed_until). Summarises status_detail: open &#x3D; unread, read, active; closed &#x3D; inactive, done, archived. | 
**StatusDetail** | **string** | Exact stored status | 
**SnoozedUntil** | **DateTime?** | ISO-8601 | 
**IsSpam** | **bool** |  | 
**Assignee** | [**ConversationAssignee**](ConversationAssignee.md) |  | 
**Team** | [**ConversationTeam**](ConversationTeam.md) |  | 
**ContactId** | **string** |  | 
**MessageCount** | **int** |  | 
**WaitingSince** | **DateTime?** | Set while the customer waits for a reply | 
**LastMessageAt** | **DateTime?** | ISO-8601 | 
**CreatedAt** | **DateTime** | ISO-8601 | 
**UpdatedAt** | **DateTime** | Last activity: a message, a status change or an assignment | 
**ClosedAt** | **DateTime?** | ISO-8601 | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

