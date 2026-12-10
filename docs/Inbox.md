# ElasticEmail.Inbox.Model.Inbox

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | Inbox id | 
**Type** | **string** | &#x60;shared&#x60;: an existing mailbox forwarded into Inbox. &#x60;domain&#x60;: a mailbox on a domain verified in Inbox. | 
**EmailAddress** | **string** | Address customers write to | 
**DisplayName** | **string** | Sender name used on outgoing mail, when configured | 
**ForwardingAddress** | **string** | Shared inboxes only: forward the mailbox to this address to receive its mail | 
**AvatarColor** | **string** | One of the avatar colors, see avatar_color on create | 
**Status** | **string** | &#x60;setup_incomplete&#x60;: forwarding not verified yet | 
**CreatedAt** | **DateTime** | ISO-8601 | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

