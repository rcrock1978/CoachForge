output "resource_group_name" {
  value = azurerm_resource_group.this.name
}

output "key_vault_uri" {
  value = module.key_vault.uri
}

output "postgres_fqdn" {
  value = module.postgres.fqdn
}

output "service_bus_namespace" {
  value = module.service_bus.namespace
}

output "application_insights_connection_string" {
  value     = module.app_insights.connection_string
  sensitive = true
}
