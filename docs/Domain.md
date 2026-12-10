# ElasticEmail.Inbox.Model.Domain

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | Domain id | 
**Name** | **string** | Domain name, lower case | 
**Status** | **string** | &#x60;pending&#x60;: not verified yet, &#x60;verified&#x60;: every record found, &#x60;failed&#x60;: the last verification missed a record | 
**DnsRecords** | [**List&lt;DomainDnsRecord&gt;**](DomainDnsRecord.md) | The records to publish; also as a zone file at GET /v1/domains/{domain}/zone-file | 
**InboxCount** | **int** | Inboxes (addresses) on the domain | 
**CreatedAt** | **DateTime** | ISO-8601 | 
**UpdatedAt** | **DateTime?** | ISO-8601 | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

