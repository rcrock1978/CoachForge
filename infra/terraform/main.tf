terraform {
  required_version = ">= 1.9.0"

  required_providers {
    azurerm = {
      source  = "hashicorp/azurerm"
      version = "~> 4.0"
    }
  }
}

provider "azurerm" {
  features {
    key_vault {
      purge_soft_delete_on_destroy = false
    }
  }
}

# Resource group per environment (T005).
resource "azurerm_resource_group" "this" {
  name     = "rg-coachforge-${var.environment}"
  location = var.location

  tags = {
    project     = "coachforge"
    environment = var.environment
    managed_by  = "terraform"
  }
}

module "key_vault" {
  source              = "./modules/key_vault"
  name                = "kv-coachforge-${var.environment}"
  resource_group_name = azurerm_resource_group.this.name
  location            = var.location
  tenant_id           = data.azurerm_client_config.current.tenant_id
}

module "postgres" {
  name                   = "psql-coachforge-${var.environment}"
  resource_group_name    = azurerm_resource_group.this.name
  location               = var.location
  sku_name               = var.postgres_sku
  storage_mb             = var.postgres_storage_mb
  administrator_login    = "coachforge_admin"
  administrator_password = data.azurerm_key_vault_secret.postgres_password.value
}

module "service_bus" {
  source              = "./modules/service_bus"
  name                = "sb-coachforge-${var.environment}"
  resource_group_name = azurerm_resource_group.this.name
  location            = var.location
}

module "app_insights" {
  source              = "./modules/app_insights"
  name                = "appi-coachforge-${var.environment}"
  resource_group_name = azurerm_resource_group.this.name
  location            = var.location
}

module "redis" {
  source              = "./modules/redis"
  name                = "redis-coachforge-${var.environment}"
  resource_group_name = azurerm_resource_group.this.name
  location            = var.location
}

data "azurerm_client_config" "current" {}

data "azurerm_key_vault_secret" "postgres_password" {
  name         = "postgres-admin-password"
  key_vault_id = module.key_vault.id
}

