variable "name" { type = string }
variable "resource_group_name" { type = string }
variable "location" { type = string }

resource "azurerm_application_insights" "this" {
  name                = var.name
  location            = var.location
  resource_group_name = var.resource_group_name
  application_type    = "web"
  retention_in_days   = 90
}

output "connection_string" { value = azurerm_application_insights.this.connection_string, sensitive = true }
output "instrumentation_key" { value = azurerm_application_insights.this.instrumentation_key, sensitive = true }
