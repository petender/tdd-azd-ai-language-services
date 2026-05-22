// ============================================================================
// AI Language Module — Azure AI Language (TextAnalytics)
// Provides sentiment, NER, key phrases, summarization, PII, language detection.
// ============================================================================

@description('AI Language resource name')
param name string

@description('Azure region')
param location string

@description('Resource tags')
param tags object

@description('Key Vault name where the AI Language key will be stored')
param keyVaultName string

@description('Log Analytics workspace resource ID for diagnostic settings')
param logAnalyticsWorkspaceResourceId string

// ============================================================================
// AI Language (Cognitive Services — TextAnalytics)
// No AVM module available; using raw Bicep.
// ============================================================================

resource aiLanguage 'Microsoft.CognitiveServices/accounts@2024-10-01' = {
  name: name
  location: location
  tags: tags
  kind: 'TextAnalytics'
  sku: {
    name: 'S'
  }
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    customSubDomainName: name
    publicNetworkAccess: 'Enabled'
    networkAcls: {
      defaultAction: 'Allow'
    }
  }
}

// ============================================================================
// Diagnostic Settings
// ============================================================================

resource diagnosticSettings 'Microsoft.Insights/diagnosticSettings@2021-05-01-preview' = {
  name: 'diag-${name}'
  scope: aiLanguage
  properties: {
    workspaceId: logAnalyticsWorkspaceResourceId
    logs: [
      { categoryGroup: 'allLogs', enabled: true }
    ]
    metrics: [
      { category: 'AllMetrics', enabled: true }
    ]
  }
}

// ============================================================================
// Store key in Key Vault
// ============================================================================

resource kv 'Microsoft.KeyVault/vaults@2023-07-01' existing = {
  name: keyVaultName
}

resource aiLanguageKeySecret 'Microsoft.KeyVault/vaults/secrets@2023-07-01' = {
  parent: kv
  name: 'ai-language-key'
  properties: {
    value: aiLanguage.listKeys().key1
  }
}

// ============================================================================
// Outputs
// ============================================================================

@description('AI Language resource ID')
output resourceId string = aiLanguage.id

@description('AI Language resource name')
output resourceName string = aiLanguage.name

@description('AI Language endpoint')
output endpoint string = aiLanguage.properties.endpoint

@description('AI Language principal ID')
output principalId string = aiLanguage.identity.principalId
