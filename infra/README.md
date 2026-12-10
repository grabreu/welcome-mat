# infra

Infrastructure for welcome-mat. It runs on the shared environment from [cloud](https://github.com/grabreu/cloud).

Run the commands from the repository root.

## Resources

| Resource                  | Name                                                           |
| ------------------------- | -------------------------------------------------------------- |
| Resource group            | `rg-welcome-mat-prd-brs`                                       |
| Container App             | `ca-welcome-mat-api-prd-brs`                                   |
| Deploy identity           | `id-welcome-mat-cd-prd-brs`                                    |
| Managed certificate       | `cert-welcome-mat-api-prd-brs` (in the shared environment)     |
| DNS records               | `api.welcome-mat` and `asuid.api.welcome-mat` on `grabreu.dev` |
| API identity              | `id-welcome-mat-api-prd-brs`                                   |
| SQL database (free offer) | `sqldb-welcome-mat` (on the shared server)                     |

## Usage

State is in the HCP Terraform workspace `welcome-mat-prd` (execution mode **Local**); CI only runs fmt and validate.

```powershell
terraform login
az login
$env:ARM_SUBSCRIPTION_ID = az account show --query id --output tsv
$env:CLOUDFLARE_API_TOKEN = Read-Host "Cloudflare token"
terraform -chdir=infra/envs/prd init
terraform -chdir=infra/envs/prd plan
terraform -chdir=infra/envs/prd apply
```

## Manual steps

Not managed by Terraform:

- Database user for the API identity, once after the database is created ([runbook](../docs/runbooks/create-database-user.md)).
- Cloudflare API token with `DNS: Edit` and `Zone: Read` on `grabreu.dev`.
- `AZURE_CLIENT_ID`, `AZURE_TENANT_ID` and `AZURE_SUBSCRIPTION_ID` secrets in the `prd` environment, used by the deploy job.
- Certificate binding, once after the certificate is created ([provider issue](https://github.com/hashicorp/terraform-provider-azurerm/issues/27362)):

  ```powershell
  az containerapp hostname bind --hostname api.welcome-mat.grabreu.dev --resource-group rg-welcome-mat-prd-brs --name ca-welcome-mat-api-prd-brs --environment (az containerapp env show --name cae-grabreu-prd-brs --resource-group rg-grabreu-prd-brs --query id --output tsv) --certificate cert-welcome-mat-api-prd-brs --validation-method CNAME
  ```

## Checks

```bash
terraform fmt -check -recursive infra
terraform -chdir=infra/envs/prd init -backend=false
terraform -chdir=infra/envs/prd validate
```
