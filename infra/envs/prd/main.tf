resource "azurerm_resource_group" "app" {
  name     = "rg-${var.workload}-${local.suffix}"
  location = var.location

  tags = local.tags
}

resource "azurerm_user_assigned_identity" "api" {
  name                = "id-${var.workload}-api-${local.suffix}"
  resource_group_name = azurerm_resource_group.app.name
  location            = azurerm_resource_group.app.location

  tags = local.tags
}

resource "azapi_resource" "database" {
  type      = "Microsoft.Sql/servers/databases@2023-08-01"
  name      = "sqldb-${var.workload}"
  parent_id = data.azurerm_mssql_server.cloud.id
  location  = azurerm_resource_group.app.location

  body = {
    sku = {
      name     = "GP_S_Gen5"
      tier     = "GeneralPurpose"
      family   = "Gen5"
      capacity = 2
    }
    properties = {
      maxSizeBytes                     = 34359738368
      requestedBackupStorageRedundancy = "Local"
      useFreeLimit                     = true
      freeLimitExhaustionBehavior      = "AutoPause"
    }
  }

  tags = local.tags

  lifecycle {
    prevent_destroy = true
  }
}

resource "azurerm_role_assignment" "api_jwt" {
  principal_id   = azurerm_user_assigned_identity.api.principal_id
  principal_type = "ServicePrincipal"

  role_definition_name = "Key Vault Secrets User"
  scope                = "${data.azurerm_key_vault.cloud.id}/secrets/${var.workload}-jwt-signing-key"
}

resource "azurerm_role_assignment" "api_resend" {
  principal_id   = azurerm_user_assigned_identity.api.principal_id
  principal_type = "ServicePrincipal"

  role_definition_name = "Key Vault Secrets User"
  scope                = "${data.azurerm_key_vault.cloud.id}/secrets/${var.workload}-resend-api-key"
}

resource "azurerm_container_app" "api" {
  name                         = "ca-${var.workload}-api-${local.suffix}"
  resource_group_name          = azurerm_resource_group.app.name
  container_app_environment_id = data.azurerm_container_app_environment.cloud.id

  revision_mode         = "Single"
  workload_profile_name = "Consumption"

  identity {
    type         = "UserAssigned"
    identity_ids = [azurerm_user_assigned_identity.api.id]
  }

  secret {
    name                = "jwt-signing-key"
    key_vault_secret_id = "${data.azurerm_key_vault.cloud.vault_uri}secrets/${var.workload}-jwt-signing-key"
    identity            = azurerm_user_assigned_identity.api.id
  }

  secret {
    name                = "resend-api-key"
    key_vault_secret_id = "${data.azurerm_key_vault.cloud.vault_uri}secrets/${var.workload}-resend-api-key"
    identity            = azurerm_user_assigned_identity.api.id
  }

  ingress {
    external_enabled = true
    target_port      = 8080

    dynamic "ip_security_restriction" {
      for_each = var.allowed_ip_ranges

      content {
        name             = "allow-${replace(replace(ip_security_restriction.value, ".", "-"), "/", "-")}"
        ip_address_range = ip_security_restriction.value
        action           = "Allow"
      }
    }

    traffic_weight {
      latest_revision = true
      percentage      = 100
    }
  }

  template {
    min_replicas = 0
    max_replicas = 1

    container {
      name   = "api"
      image  = "ghcr.io/grabreu/welcome-mat-api:e52168042ff91b32503efa3f38bceb746a798f6a"
      cpu    = 0.25
      memory = "0.5Gi"

      env {
        name  = "ASPNETCORE_FORWARDEDHEADERS_ENABLED"
        value = "true"
      }

      env {
        name  = "ConnectionStrings__SqlServer"
        value = "Server=tcp:${data.azurerm_mssql_server.cloud.fully_qualified_domain_name},1433;Database=${azapi_resource.database.name};Authentication=Active Directory Managed Identity;User Id=${azurerm_user_assigned_identity.api.client_id};Encrypt=True;Connect Timeout=60"
      }

      env {
        name        = "Modules__Identity__Jwt__SigningKey"
        secret_name = "jwt-signing-key"
      }

      env {
        name  = "Modules__Notifications__Email__Host"
        value = "smtp.resend.com"
      }

      env {
        name  = "Modules__Notifications__Email__FromAddress"
        value = "${var.workload}@mail.grabreu.dev"
      }

      env {
        name  = "Modules__Notifications__Email__Username"
        value = "resend"
      }

      env {
        name        = "Modules__Notifications__Email__Password"
        secret_name = "resend-api-key"
      }

      liveness_probe {
        transport = "HTTP"
        port      = 8080
        path      = "/health/live"
      }

      readiness_probe {
        transport = "HTTP"
        port      = 8080
        path      = "/health/ready"
      }
    }
  }

  lifecycle {
    ignore_changes = [template[0].container[0].image]
  }

  tags = local.tags

  depends_on = [azurerm_role_assignment.api_jwt, azurerm_role_assignment.api_resend]
}

resource "cloudflare_dns_record" "api" {
  zone_id = data.cloudflare_zone.main.zone_id
  name    = local.api_hostname
  type    = "CNAME"
  content = azurerm_container_app.api.ingress[0].fqdn
  ttl     = 1
  proxied = false
}

resource "cloudflare_dns_record" "api_verification" {
  zone_id = data.cloudflare_zone.main.zone_id
  name    = "asuid.${local.api_hostname}"
  type    = "TXT"
  content = "\"${azurerm_container_app.api.custom_domain_verification_id}\""
  ttl     = 1
}

resource "azurerm_container_app_custom_domain" "api" {
  name             = local.api_hostname
  container_app_id = azurerm_container_app.api.id

  depends_on = [cloudflare_dns_record.api, cloudflare_dns_record.api_verification]

  lifecycle {
    ignore_changes = [certificate_binding_type, container_app_environment_certificate_id]
  }
}

resource "azurerm_container_app_environment_managed_certificate" "api" {
  name                         = "cert-${var.workload}-api-${local.suffix}"
  container_app_environment_id = data.azurerm_container_app_environment.cloud.id
  subject_name                 = local.api_hostname
  domain_control_validation    = "CNAME"

  tags = local.tags

  depends_on = [azurerm_container_app_custom_domain.api]
}

resource "azurerm_user_assigned_identity" "cd" {
  name                = "id-${var.workload}-cd-${local.suffix}"
  resource_group_name = azurerm_resource_group.app.name
  location            = azurerm_resource_group.app.location

  tags = local.tags
}

resource "azurerm_federated_identity_credential" "cd" {
  name                      = "github-prd"
  user_assigned_identity_id = azurerm_user_assigned_identity.cd.id

  issuer   = "https://token.actions.githubusercontent.com"
  audience = ["api://AzureADTokenExchange"]
  subject  = "repo:grabreu@314079170/welcome-mat@1488495926:environment:prd"
}

resource "azurerm_role_assignment" "cd_app" {
  principal_id   = azurerm_user_assigned_identity.cd.principal_id
  principal_type = "ServicePrincipal"

  role_definition_name = "Container Apps Contributor"
  scope                = azurerm_container_app.api.id
}
