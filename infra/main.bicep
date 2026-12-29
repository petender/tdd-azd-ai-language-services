targetScope = 'resourceGroup'

// ============================================================================
// Parameters
// ============================================================================

@description('Azure region for all resources')
param location string = 'eastus2'

@description('Environment name used in resource naming (e.g., demo, dev)')
@minLength(1)
@maxLength(10)
param environment string

@description('Project name for tagging')
param projectName string = 'ai-language-services'

@description('Principal ID of the deploying user. Azure Developer CLI populates this automatically.')
param principalId string = ''

// ============================================================================
// Variables
// ============================================================================

var uniqueSuffix = uniqueString(resourceGroup().id)

var tags = {
  Environment: environment
  ManagedBy: 'Bicep'
  Project: projectName
  SecurityControl: 'Ignore'
}

// Resource naming — CAF conventions
var logAnalyticsName = 'log-${projectName}-${environment}'
var appInsightsName = 'appi-${projectName}-${environment}'
var kvName = 'kv-${take('ailang', 6)}-${take(environment, 3)}-${take(uniqueSuffix, 6)}'
var appServicePlanName = 'asp-${projectName}-${environment}'
var appServiceName = 'app-${projectName}-${environment}-${take(uniqueSuffix, 4)}'
var cosmosAccountName = 'cosmos-${projectName}-${environment}-${take(uniqueSuffix, 4)}'
var aiLanguageName = 'lang-${projectName}-${environment}-${take(uniqueSuffix, 4)}'
var aiTranslatorName = 'trans-${projectName}-${environment}-${take(uniqueSuffix, 4)}'

// Role definition IDs
var keyVaultAdminRoleId = '00482a5a-887f-4fb3-b363-3b7fe8e74483'
var keyVaultSecretsUserRoleId = '4633458b-17de-408a-b874-0445c86b69e6'
var cosmosDbDataContributorRoleId = '00000000-0000-0000-0000-000000000002'

// Cosmos DB configuration
var cosmosDatabaseName = 'hoteldb'

// ============================================================================
// Resource Group Tags
// ============================================================================

@description('Apply standard tags to the resource group itself')
resource rgTags 'Microsoft.Resources/tags@2024-03-01' = {
  name: 'default'
  properties: {
    tags: tags
  }
}

// ============================================================================
// Module Deployments — Phase 1: Monitoring
// ============================================================================

module monitoring 'modules/monitoring.bicep' = {
  name: 'monitoring-deploy'
  params: {
    logAnalyticsName: logAnalyticsName
    appInsightsName: appInsightsName
    location: location
    tags: tags
  }
}

// ============================================================================
// Module Deployments — Phase 2: Security (Key Vault)
// ============================================================================

module keyVault 'modules/key-vault.bicep' = {
  name: 'key-vault-deploy'
  params: {
    name: kvName
    location: location
    tags: tags
    logAnalyticsWorkspaceResourceId: monitoring.outputs.logAnalyticsResourceId
  }
}

// ============================================================================
// Module Deployments — Phase 3: AI Services
// ============================================================================

module aiLanguage 'modules/ai-language.bicep' = {
  name: 'ai-language-deploy'
  params: {
    name: aiLanguageName
    location: location
    tags: tags
    logAnalyticsWorkspaceResourceId: monitoring.outputs.logAnalyticsResourceId
  }
}

module aiTranslator 'modules/ai-translator.bicep' = {
  name: 'ai-translator-deploy'
  params: {
    name: aiTranslatorName
    location: location
    tags: tags
    logAnalyticsWorkspaceResourceId: monitoring.outputs.logAnalyticsResourceId
  }
}

// ============================================================================
// Module Deployments — Phase 4: Data (Cosmos DB)
// ============================================================================

module cosmosDb 'modules/cosmos-db.bicep' = {
  name: 'cosmos-db-deploy'
  params: {
    accountName: cosmosAccountName
    databaseName: cosmosDatabaseName
    location: location
    tags: tags
    logAnalyticsWorkspaceResourceId: monitoring.outputs.logAnalyticsResourceId
  }
}

// ============================================================================
// Module Deployments — Phase 5: Compute (App Service)
// ============================================================================

module appService 'modules/app-service.bicep' = {
  name: 'app-service-deploy'
  params: {
    planName: appServicePlanName
    appName: appServiceName
    location: location
    tags: tags
    appInsightsConnectionString: monitoring.outputs.appInsightsConnectionString
    keyVaultUri: keyVault.outputs.vaultUri
    cosmosEndpoint: cosmosDb.outputs.endpoint
    cosmosDatabaseName: cosmosDatabaseName
    aiLanguageEndpoint: aiLanguage.outputs.endpoint
    aiTranslatorEndpoint: aiTranslator.outputs.endpoint
    logAnalyticsWorkspaceResourceId: monitoring.outputs.logAnalyticsResourceId
  }
}

// ============================================================================
// Role Assignments — App Service MI → Key Vault Secrets User
// ============================================================================

resource kv 'Microsoft.KeyVault/vaults@2023-07-01' existing = {
  name: kvName
  dependsOn: [keyVault]
}

resource appServiceKvSecretsUser 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(kv.id, appServiceName, keyVaultSecretsUserRoleId)
  scope: kv
  // App principal dependency is already established by appService.outputs.
  properties: {
    roleDefinitionId: subscriptionResourceId(
      'Microsoft.Authorization/roleDefinitions',
      keyVaultSecretsUserRoleId
    )
    principalId: appService.outputs.principalId
    principalType: 'ServicePrincipal'
  }
}

// ============================================================================
// Role Assignments — App Service MI → Cosmos DB Data Contributor
// ============================================================================

resource cosmosAccount 'Microsoft.DocumentDB/databaseAccounts@2024-05-15' existing = {
  name: cosmosAccountName
  dependsOn: [cosmosDb]
}

resource appServiceCosmosRole 'Microsoft.DocumentDB/databaseAccounts/sqlRoleAssignments@2024-05-15' = {
  name: guid(cosmosAccount.id, appServiceName, cosmosDbDataContributorRoleId)
  parent: cosmosAccount
  // App principal dependency is already established by appService.outputs.
  properties: {
    roleDefinitionId: '${cosmosAccount.id}/sqlRoleDefinitions/${cosmosDbDataContributorRoleId}'
    principalId: appService.outputs.principalId
    scope: cosmosAccount.id
  }
}

// ============================================================================
// App Service MI → Cognitive Services User (Language and Translator)
// ============================================================================

var cognitiveServicesUserRoleId = 'a97b65f3-24c7-4388-baec-2e87135dc908'

resource aiLanguageAccount 'Microsoft.CognitiveServices/accounts@2024-10-01' existing = {
  name: aiLanguageName
  dependsOn: [aiLanguage]
}

resource aiTranslatorAccount 'Microsoft.CognitiveServices/accounts@2024-10-01' existing = {
  name: aiTranslatorName
  dependsOn: [aiTranslator]
}

resource appServiceLanguageRole 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(aiLanguageAccount.id, appServiceName, cognitiveServicesUserRoleId)
  scope: aiLanguageAccount
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', cognitiveServicesUserRoleId)
    principalId: appService.outputs.principalId
    principalType: 'ServicePrincipal'
  }
}

resource appServiceTranslatorRole 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(aiTranslatorAccount.id, appServiceName, cognitiveServicesUserRoleId)
  scope: aiTranslatorAccount
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', cognitiveServicesUserRoleId)
    principalId: appService.outputs.principalId
    principalType: 'ServicePrincipal'
  }
}

// ============================================================================
// Deployer Data Plane Access — Key Vault Administrator
// ============================================================================

resource deployerKvAdmin 'Microsoft.Authorization/roleAssignments@2022-04-01' = if (!empty(principalId)) {
  name: guid(kv.id, principalId, keyVaultAdminRoleId)
  scope: kv
  properties: {
    roleDefinitionId: subscriptionResourceId(
      'Microsoft.Authorization/roleDefinitions',
      keyVaultAdminRoleId
    )
    principalId: principalId
    principalType: 'User'
  }
}

// ============================================================================
// Deployer Data Plane Access — Cosmos DB Data Contributor
// ============================================================================

resource deployerCosmosRole 'Microsoft.DocumentDB/databaseAccounts/sqlRoleAssignments@2024-05-15' = if (!empty(principalId)) {
  name: guid(cosmosAccount.id, principalId, cosmosDbDataContributorRoleId)
  parent: cosmosAccount
  properties: {
    roleDefinitionId: '${cosmosAccount.id}/sqlRoleDefinitions/${cosmosDbDataContributorRoleId}'
    principalId: principalId
    scope: cosmosAccount.id
  }
}

// ============================================================================
// Outputs
// ============================================================================

@description('App Service default hostname')
output appServiceUrl string = 'https://${appService.outputs.defaultHostname}'

@description('App Service name')
output appServiceName string = appService.outputs.resourceName

@description('Cosmos DB endpoint')
output cosmosEndpoint string = cosmosDb.outputs.endpoint

@description('Cosmos DB database name')
output cosmosDatabaseName string = cosmosDatabaseName

@description('Key Vault name')
output keyVaultName string = keyVault.outputs.resourceName

@description('Key Vault URI')
output keyVaultUri string = keyVault.outputs.vaultUri

@description('AI Language endpoint')
output aiLanguageEndpoint string = aiLanguage.outputs.endpoint

@description('AI Translator endpoint')
output aiTranslatorEndpoint string = aiTranslator.outputs.endpoint

@description('Log Analytics workspace name')
output logAnalyticsName string = monitoring.outputs.logAnalyticsName

@description('Application Insights name')
output appInsightsName string = monitoring.outputs.appInsightsName
