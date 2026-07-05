variable "environment" {
  description = "Deployment environment (dev, staging, prod)."
  type        = string
  default     = "dev"
}

variable "location" {
  description = "Azure region."
  type        = string
  default     = "eastus"
}

variable "postgres_sku" {
  description = "PostgreSQL Flexible Server SKU name."
  type        = string
  default     = "Standard_D4s_v3" # 4 vCore per research R-7 / plan.md
}

variable "postgres_storage_mb" {
  description = "PostgreSQL storage in MB."
  type        = number
  default     = 32768 # 32 GiB
}
