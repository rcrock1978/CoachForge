variable "name" { type = string }
variable "resource_group_name" { type = string }
variable "location" { type = string }
variable "tenant_id" { type = string }
variable "sku_name" { type = string, default = "premium" }

resource "azurerm_key_vault" "this" {
  name                       = var.name
  location                   = var.location
  resource_group_name        = var.resource_group_name
  tenant_id                  = var.tenant_id
  sku_name                   = var.sku_name
  soft_delete_retention_days = 90
  enable_rbac_authorization  = true
  purge_protection_enabled   = true

  tags = {
    project = "coachforge"
  }
}

output "uri" { value = azurerm_key_vault.this.vault_uri }
output "id" { value = azurerm_key_vault.this.id }
