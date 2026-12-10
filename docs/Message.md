# ElasticEmail.Inbox.Model.Message

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | Message id | 
**ConversationId** | **string** |  | 
**ChannelType** | **string** |  | 
**Direction** | **string** | &#x60;internal&#x60;: an internal note | 
**IsInternalNote** | **bool** |  | 
**Subject** | **string** |  | 
**Text** | **string** | Plain text body | 
**Html** | **string** |  | 
**From** | **string** | Address or phone number of the sender | 
**FromName** | **string** |  | 
**To** | **List&lt;string&gt;** |  | 
**Cc** | **List&lt;string&gt;** |  | 
**Bcc** | **List&lt;string&gt;** | Outbound mail only | 
**ReplyTo** | **string** |  | 
**Headers** | [**MessageHeaders**](MessageHeaders.md) |  | 
**ThreadId** | **string** | Parent message id of an in-app reply thread | 
**Author** | [**MessageAuthor**](MessageAuthor.md) |  | 
**CreatedAt** | **DateTime** | ISO-8601 | 
**SentAt** | **DateTime?** | Outbound: when the agent sent it | 
**ReceivedAt** | **DateTime?** | Inbound: when Inbox received it | 
**Delivery** | [**MessageDelivery**](MessageDelivery.md) |  | 
**Authentication** | [**MessageAuthentication**](MessageAuthentication.md) |  | 
**Spam** | [**MessageSpam**](MessageSpam.md) |  | 
**Attachments** | [**List&lt;AttachmentMeta&gt;**](AttachmentMeta.md) |  | 
**Tags** | [**List&lt;MessageTagsInner&gt;**](MessageTagsInner.md) |  | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

