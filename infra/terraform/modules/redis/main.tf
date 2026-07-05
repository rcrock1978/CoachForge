variable "name" { type = string }
variable "resource_group_name" { type = string }
variable "location" { type = string }
variable "capacity" { type = number, default = 1 }
variable "family" { type = string, default = "C" }
variable "sku_name" { type = string, default = "Basic" }

resource "azurerm_redis_cache" "this" {
  name                = var.name
  location            = var.location
  resource_group_name = var.resource_group_name
  capacity            = var.capacity
  family              = var.family
  sku_name            = var.sku_name

  redis_configuration {
    enable_authentication = true
  }
}

output "hostname" { value = azurerm_redis_cache.this.hostname }
output "id" { value = azurerm_redis_cache.this.id }
