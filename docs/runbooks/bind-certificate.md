# Bind the managed certificate

> **Status:** tested on 2026-12-11

Once, after `terraform apply` creates the certificate `cert-welcome-mat-api-prd-brs` in the shared environment. Terraform cannot bind it to the custom domain ([provider issue](https://github.com/hashicorp/terraform-provider-azurerm/issues/27362)).

## Steps

1. Bind the certificate to the hostname:

   ```powershell
   az containerapp hostname bind --hostname api.welcome-mat.grabreu.dev --resource-group rg-welcome-mat-prd-brs --name ca-welcome-mat-api-prd-brs --environment (az containerapp env show --name cae-grabreu-prd-brs --resource-group rg-grabreu-prd-brs --query id --output tsv) --certificate cert-welcome-mat-api-prd-brs --validation-method CNAME
   ```
