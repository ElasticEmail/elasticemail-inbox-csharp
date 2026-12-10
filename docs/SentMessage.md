# ElasticEmail.Inbox.Model.SentMessage

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | Message id | 
**ConversationId** | **string** | Conversation id | 
**InboxId** | **string** | Inbox it was sent from | 
**Type** | **string** |  | 
**Status** | **string** | &#x60;queued&#x60;: stored, not handed to the provider yet. &#x60;sending&#x60;: accepted by the provider, delivery not confirmed yet (updated by the status check a few minutes later). &#x60;sent&#x60;: delivered. &#x60;error&#x60;: delivery failed, see the message in the app. | 
**From** | **string** | The actual From address. Shared inboxes send from their internal forwarding address (…@….inbox…) unless a From address is configured on the inbox; domain inboxes send from the domain mailbox. | 
**ReplyTo** | **string** |  | 
**To** | **List&lt;string&gt;** |  | 
**Cc** | **List&lt;string&gt;** |  | 
**Bcc** | **List&lt;string&gt;** |  | 
**Subject** | **string** |  | 
**Text** | **string** |  | 
**Html** | **string** |  | 
**InReplyTo** | **string** | Message-ID of the e-mail this one answers | 
**ProviderMessageId** | **string** | Elastic Email MessageID, once accepted | 
**Attachments** | [**List&lt;SentMessageAttachmentsInner&gt;**](SentMessageAttachmentsInner.md) |  | 
**CreatedAt** | **DateTime** |  | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

