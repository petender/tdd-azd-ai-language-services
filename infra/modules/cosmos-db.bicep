// ============================================================================
// Cosmos DB Module — Serverless NoSQL account with hotel containers
// Stores bookings, reviews, and cached AI analysis results.
// ============================================================================

@description('Cosmos DB account name')
param accountName string

@description('Cosmos DB database name')
param databaseName string

@description('Azure region')
param location string

@description('Resource tags')
param tags object

@description('Log Analytics workspace resource ID for diagnostic settings')
param logAnalyticsWorkspaceResourceId string

// ============================================================================
// Cosmos DB Account (AVM)
// ============================================================================

module cosmosAccount 'br/public:avm/res/document-db/database-account:0.10.0' = {
  name: '${accountName}-deploy'
  params: {
    name: accountName
    location: location
    tags: tags
    locations: [
      {
        locationName: location
        failoverPriority: 0
        isZoneRedundant: false
      }
    ]
    networkRestrictions: {
      publicNetworkAccess: 'Enabled'
      ipRules: []
      virtualNetworkRules: []
    }
    capabilitiesToAdd: [
      'EnableServerless'
    ]
    sqlDatabases: [
      {
        name: databaseName
        containers: [
          {
            name: 'bookings'
            paths: ['/guestId']
          }
          {
            name: 'reviews'
            paths: ['/hotelId']
          }
          {
            name: 'airesults'
            paths: ['/reviewId']
          }
        ]
      }
    ]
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

@description('Cosmos DB account resource ID')
output resourceId string = cosmosAccount.outputs.resourceId

@description('Cosmos DB account name')
output resourceName string = cosmosAccount.outputs.name

@description('Cosmos DB account endpoint')
output endpoint string = cosmosAccount.outputs.endpoint
