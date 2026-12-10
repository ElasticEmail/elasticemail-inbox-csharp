# ElasticEmail.Inbox.Model.DomainConnect

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Supported** | **bool** | true: the domain&#39;s DNS provider can apply Inbox&#39;s records through &#x60;url&#x60; | 
**ProviderName** | **string** | The DNS provider, when it was found | 
**Url** | **string** | Signed Domain Connect link; open it in a browser, sign in at the DNS provider and approve the change. Then verify the domain. | 
**Reason** | **string** | Why &#x60;supported&#x60; is false: &#x60;not_configured&#x60; (not set up on this server), &#x60;no_provider&#x60; (the DNS provider does not do Domain Connect), &#x60;template_not_supported&#x60; (it does, without the Inbox template), &#x60;records_unavailable&#x60; (the DKIM key is not known yet), &#x60;lookup_failed&#x60; (the provider could not be reached; retry later). Publish the records by hand or with the zone file instead. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

