# ElasticEmail.Inbox.Model.ForwardMessageRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**To** | **List&lt;string&gt;** | Recipients | 
**Cc** | **List&lt;string&gt;** | Cc recipients | [optional] 
**Bcc** | **List&lt;string&gt;** | Bcc recipients | [optional] 
**Comment** | **string** | Plain text written above the forwarded message | [optional] 
**CommentHtml** | **string** | HTML version of the comment | [optional] 
**IncludeAttachments** | **bool** | Attach the original files again | [optional] [default to true]
**Headers** | **Dictionary&lt;string, string&gt;** | Extra headers. Only &#x60;X-…&#x60; (not X-ElasticEmail-*) and List-Unsubscribe, List-Unsubscribe-Post, List-Id, Auto-Submitted, Precedence; at most 20, one line each. | [optional] 
**Attachments** | [**List&lt;AttachmentInput&gt;**](AttachmentInput.md) | Extra files; the 15 files / 9.5 MB limit counts the original ones too | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

