// ============================================================================
// App Service Module — .NET 10 Linux web app for hotel reservation demo
// ============================================================================

@description('App Service Plan name')
param planName string

@description('App Service name')
param appName string

@description('Azure region')
param location string

@description('Resource tags')
param tags object

@description('Application Insights connection string')
param appInsightsConnectionString string

@description('Key Vault URI')
param keyVaultUri string

@description('Cosmos DB endpoint')
param cosmosEndpoint string

@description('Cosmos DB database name')
param cosmosDatabaseName string

@description('AI Language endpoint')
param aiLanguageEndpoint string

@description('AI Translator endpoint')
param aiTranslatorEndpoint string

@description('Log Analytics workspace resource ID for diagnostic settings')
param logAnalyticsWorkspaceResourceId string

// ============================================================================
// App Service Plan (AVM)
// ============================================================================

module appServicePlan 'br/public:avm/res/web/serverfarm:0.4.0' = {
  name: '${planName}-deploy'
  params: {
    name: planName
    location: location
    tags: tags
    kind: 'linux'
    skuName: 'B1'
    skuCapacity: 1
    reserved: true
  }
}

// ============================================================================
// App Service (AVM)
// ============================================================================

module appService 'br/public:avm/res/web/site:0.12.0' = {
  name: '${appName}-deploy'
  params: {
    name: appName
    location: location
    tags: union(tags, { 'azd-service-name': 'web' })
    kind: 'app,linux'
    serverFarmResourceId: appServicePlan.outputs.resourceId
    managedIdentities: {
      systemAssigned: true
    }
    siteConfig: {
      linuxFxVersion: 'DOTNETCORE|10.0'
      alwaysOn: true
      minTlsVersion: '1.2'
      ftpsState: 'Disabled'
      http20Enabled: true
    }
    appSettingsKeyValuePairs: {
      AZURE_KEY_VAULT_URI: keyVaultUri
      AZURE_COSMOS_ENDPOINT: cosmosEndpoint
      AZURE_COSMOS_DATABASE: cosmosDatabaseName
      AI_LANGUAGE_ENDPOINT: aiLanguageEndpoint
      AI_TRANSLATOR_ENDPOINT: aiTranslatorEndpoint
      APPLICATIONINSIGHTS_CONNECTION_STRING: appInsightsConnectionString
    }
    diagnosticSettings: [
      {
        workspaceResourceId: logAnalyticsWorkspaceResourceId
        logCategoriesAndGroups: [
          { categoryGroup: 'allLogs', enabled: true }
        ]
        metricCategories: [
          { category: 'AllMetrics', enabled: true }
        ]
      }
    ]
  }
}

// ============================================================================
// Outputs
// ============================================================================

@description('App Service resource ID')
output resourceId string = appService.outputs.resourceId

@description('App Service name')
output resourceName string = appService.outputs.name

@description('App Service default hostname')
output defaultHostname string = appService.outputs.defaultHostname

@description('App Service system-assigned managed identity principal ID')
output principalId string = appService.outputs.systemAssignedMIPrincipalId
