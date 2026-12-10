# ElasticEmail.Inbox.Model.SendEmailRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**To** | **List&lt;string&gt;** | Recipients | 
**Cc** | **List&lt;string&gt;** | Cc recipients | [optional] 
**Bcc** | **List&lt;string&gt;** | Bcc recipients (never shown to others) | [optional] 
**Subject** | **string** |  | 
**Text** | **string** | Plain text body. Send &#x60;text&#x60;, &#x60;html&#x60; or both. | [optional] 
**Html** | **string** | HTML body. Defaults to the plain text when omitted. | [optional] 
**ReplyTo** | **string** | Where replies should go, instead of the inbox itself | [optional] 
**Headers** | **Dictionary&lt;string, string&gt;** | Extra headers. Only &#x60;X-…&#x60; (not X-ElasticEmail-*) and List-Unsubscribe, List-Unsubscribe-Post, List-Id, Auto-Submitted, Precedence; at most 20, one line each. | [optional] 
**Attachments** | [**List&lt;AttachmentInput&gt;**](AttachmentInput.md) | Files to attach: at most 15, 9.5 MB in total after decoding. Executables and scripts are refused. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

