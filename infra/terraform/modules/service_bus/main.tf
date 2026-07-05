variable "name" { type = string }
variable "resource_group_name" { type = string }
variable "location" { type = string }
variable "sku" { type = string, default = "Standard" }

resource "azurerm_servicebus_namespace" "this" {
  name                = var.name
  location            = var.location
  resource_group_name = var.resource_group_name
  sku                 = var.sku
}

output "namespace" { value = azurerm_servicebus_namespace.this.name }
output "id" { value = azurerm_servicebus_namespace.this.id }
