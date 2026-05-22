// ============================================================================
// AI Translator Module — Azure AI Translator (TextTranslation)
// Provides multi-language text translation.
// ============================================================================

@description('AI Translator resource name')
param name string

@description('Azure region')
param location string

@description('Resource tags')
param tags object

@description('Key Vault name where the Translator key will be stored')
param keyVaultName string

@description('Log Analytics workspace resource ID for diagnostic settings')
param logAnalyticsWorkspaceResourceId string

// ============================================================================
// AI Translator (Cognitive Services — TextTranslation)
// No AVM module available; using raw Bicep.
// ============================================================================

resource aiTranslator 'Microsoft.CognitiveServices/accounts@2024-10-01' = {
  name: name
  location: location
  tags: tags
  kind: 'TextTranslation'
  sku: {
    name: 'S1'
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
  scope: aiTranslator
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

resource aiTranslatorKeySecret 'Microsoft.KeyVault/vaults/secrets@2023-07-01' = {
  parent: kv
  name: 'ai-translator-key'
  properties: {
    value: aiTranslator.listKeys().key1
  }
}

// ============================================================================
// Outputs
// ============================================================================

@description('AI Translator resource ID')
output resourceId string = aiTranslator.id

@description('AI Translator resource name')
output resourceName string = aiTranslator.name

@description('AI Translator endpoint')
output endpoint string = aiTranslator.properties.endpoint

@description('AI Translator principal ID')
output principalId string = aiTranslator.identity.principalId
