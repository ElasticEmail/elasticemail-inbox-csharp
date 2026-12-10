# ElasticEmail.Inbox.Model.WebhookWithSecret

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | Webhook endpoint id | 
**Url** | **string** |  | 
**Description** | **string** |  | 
**EventTypes** | **List&lt;string&gt;** |  | 
**InboxIds** | **List&lt;string&gt;** |  | 
**Enabled** | **bool** |  | 
**DisabledReason** | **string** | Set when Inbox turned the endpoint off after sustained failures | 
**DisabledAt** | **string** |  | 
**ConsecutiveFailures** | **int** |  | 
**FailingSince** | **string** |  | 
**LastSuccessAt** | **string** |  | 
**LastFailureAt** | **string** |  | 
**CreatedAt** | **string** |  | 
**UpdatedAt** | **string** |  | 
**Secret** | **string** | Signing secret (&#x60;whsec_…&#x60;). Shown only in this response; store it now. null when the response is a replay of the same Idempotency-Key: the secret is never stored for replays (see &#x60;remedies&#x60;). | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

