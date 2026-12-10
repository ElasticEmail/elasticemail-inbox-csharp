# ElasticEmail.Inbox.Model.NextAction

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | operationId of the suggested call | 
**Summary** | **string** |  | 
**Method** | **string** |  | 
**Path** | **string** | Path with known parameters filled in | 
**RequiredScope** | **string** |  | 
**Allowed** | **bool** | false when this key lacks required_scope | 
**McpTool** | **string** | Same call as an MCP tool | [optional] 
**Args** | **Dictionary&lt;string, Object&gt;** | Prefilled arguments: MCP tool arguments; for REST the ones not in the path go in the query (GET) or body | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

