# ElasticEmail.Inbox.Model.UpdateConversationRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Status** | **string** | &#x60;snoozed&#x60; needs snooze_until | [optional] 
**SnoozeUntil** | **DateTime** | ISO-8601, in the future; required with status &#x60;snoozed&#x60; | [optional] 
**AssigneeId** | **string** | Agent (user) id; null unassigns | [optional] 
**TeamId** | **string** | Team id; null unassigns | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

