output "api_url" {
  value = "https://${local.api_hostname}"
}

output "cd_client_id" {
  value = azurerm_user_assigned_identity.cd.client_id
}
