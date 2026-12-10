# ElasticEmail.Inbox.Model.WebhookDelivery

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | Delivery id | 
**WebhookId** | **string** | Webhook endpoint id | 
**EventId** | **string** | Also the &#x60;webhook-id&#x60; header of the request | 
**EventType** | **string** |  | 
**Status** | **string** |  | 
**AttemptCount** | **int** |  | 
**LastAttempt** | [**WebhookDeliveryLastAttempt**](WebhookDeliveryLastAttempt.md) |  | 
**Attempts** | [**List&lt;WebhookDeliveryAttemptsInner&gt;**](WebhookDeliveryAttemptsInner.md) | Most recent last, at most 20 | 
**NextRetryAt** | **string** |  | 
**CreatedAt** | **string** |  | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

