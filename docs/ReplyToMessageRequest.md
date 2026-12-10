# ElasticEmail.Inbox.Model.ReplyToMessageRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Text** | **string** | Plain text body. Send &#x60;text&#x60;, &#x60;html&#x60; or both. | [optional] 
**Html** | **string** | HTML body. Defaults to the plain text when omitted. | [optional] 
**ReplyAll** | **bool** | Also keep the other original recipients (on Cc) | [optional] [default to false]
**Cc** | **List&lt;string&gt;** | Replaces the computed Cc | [optional] 
**Bcc** | **List&lt;string&gt;** | Bcc recipients | [optional] 
**Headers** | **Dictionary&lt;string, string&gt;** | Extra headers. Only &#x60;X-…&#x60; (not X-ElasticEmail-*) and List-Unsubscribe, List-Unsubscribe-Post, List-Id, Auto-Submitted, Precedence; at most 20, one line each. | [optional] 
**Attachments** | [**List&lt;AttachmentInput&gt;**](AttachmentInput.md) | Files to attach: at most 15, 9.5 MB in total after decoding. Executables and scripts are refused. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

