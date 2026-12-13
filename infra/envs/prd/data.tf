data "azurerm_resource_group" "cloud" {
  name = "rg-grabreu-${local.suffix}"
}

data "azurerm_container_app_environment" "cloud" {
  name                = "cae-grabreu-${local.suffix}"
  resource_group_name = data.azurerm_resource_group.cloud.name
}

data "azurerm_mssql_server" "cloud" {
  name                = "sql-grabreu-${local.suffix}"
  resource_group_name = data.azurerm_resource_group.cloud.name
}

data "azurerm_key_vault" "cloud" {
  name                = "kv-grabreu-${local.suffix}"
  resource_group_name = data.azurerm_resource_group.cloud.name
}

data "cloudflare_zone" "main" {
  filter = {
    name = "grabreu.dev"
  }
}
