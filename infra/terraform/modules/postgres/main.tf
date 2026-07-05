variable "name" { type = string }
variable "resource_group_name" { type = string }
variable "location" { type = string }
variable "sku_name" { type = string, default = "Standard_D4s_v3" }
variable "storage_mb" { type = number, default = 32768 }
variable "administrator_login" { type = string }
variable "administrator_password" { type = string, sensitive = true }
variable "subnet_id" { type = string, default = null }

resource "azurerm_postgresql_flexible_server" "this" {
  name                   = var.name
  resource_group_name    = var.resource_group_name
  location               = var.location
  version                = "16"
  delegated_subnet_id    = var.subnet_id
  administrator_login    = var.administrator_login
  administrator_password = var.administrator_password
  zone                   = "1"
  storage_mb             = var.storage_mb
  sku_name               = var.sku_name

  authentication {
    active_directory_auth_enabled = true
    password_auth_enabled         = true
  }
}

resource "azurerm_postgresql_flexible_server_database" "coachforge" {
  name      = "coachforge"
  server_id = azurerm_postgresql_flexible_server.this.id
  collation = "en_US.utf8"
}

resource "azurerm_postgresql_flexible_server_configuration" "pgvector" {
  name      = "shared_preload_libraries"
  server_id = azurerm_postgresql_flexible_server.this.id
  value     = "vector"
}

output "fqdn" { value = azurerm_postgresql_flexible_server.this.fqdn }
output "id" { value = azurerm_postgresql_flexible_server.this.id }
