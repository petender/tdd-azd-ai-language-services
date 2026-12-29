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
    disableLocalAuth: true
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
