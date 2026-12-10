
// Azure App Service infrastructure for the BP Calculator

param location string = resourceGroup().location

// Reference the existing App Service Plan without redeploying it.
resource existingAppServicePlan 'Microsoft.Web/serverfarms@2023-12-01' existing = {
  name: 'asp-bp-calculator'
}

// Define the production Blood Pressure Calculator website.
resource productionWebApp 'Microsoft.Web/sites@2023-12-01' = {
  name: 'bp-calculator-jomzi'
  location: location
  kind: 'app'

  // Preserve the link between the Web App and Application Insights.
  tags: {
    'hidden-link: /app-insights-resource-id': resourceId('microsoft.insights/components', 'bp-calculator-jomzi')
  }

  properties: {
    serverFarmId: existingAppServicePlan.id
    httpsOnly: true
    siteConfig: {
      netFrameworkVersion: 'v10.0'
    }
  }
}

// Reference the existing staging deployment slot without modifying it.
#disable-next-line no-unused-existing-resources
resource stagingSlot 'Microsoft.Web/sites/slots@2023-12-01' existing = {
  parent: productionWebApp
  name: 'staging'
}
