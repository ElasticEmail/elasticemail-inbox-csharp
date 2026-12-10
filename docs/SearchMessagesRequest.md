# ElasticEmail.Inbox.Model.SearchMessagesRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Query** | **string** | Words to find. \&quot;quoted phrase\&quot; matches the phrase, -word excludes a word. | 
**InboxId** | **string** | Only conversations of this inbox (channel) | [optional] 
**Status** | **string** | Simple &#x60;open&#x60;, &#x60;closed&#x60; or &#x60;snoozed&#x60; (matches every stored status it summarises: open &#x3D; unread, read, active; closed &#x3D; inactive, done, archived), or one exact stored status (&#x60;unread&#x60;, &#x60;read&#x60;, &#x60;active&#x60;, &#x60;inactive&#x60;, &#x60;snoozed&#x60;, &#x60;done&#x60;, &#x60;archived&#x60;, as in &#x60;status_detail&#x60;). | [optional] 
**ChannelType** | **string** |  | [optional] 
**AssigneeId** | **string** | Assigned agent id, or &#x60;none&#x60; for conversations without an agent | [optional] 
**TeamId** | **string** | Assigned team id, or &#x60;none&#x60; for conversations without a team | [optional] 
**TagId** | **string** | Only conversations with a message carrying this tag | [optional] 
**ConversationId** | **string** | Search inside one conversation | [optional] 
**CreatedAfter** | **DateTime** | Message created at or after | [optional] 
**CreatedBefore** | **DateTime** | Message created before | [optional] 
**IncludeNotes** | **bool** | Also return internal notes (never sent to the customer). Needs the conversations:read scope in addition to messages:read. | [optional] 
**Limit** | **int** | Page size, 1-100 | [optional] [default to 20]
**Cursor** | **string** | &#x60;next_cursor&#x60; from the previous page | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

