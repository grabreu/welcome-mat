# infra

Infrastructure for welcome-mat. It runs on the shared environment from [cloud](https://github.com/grabreu/cloud).

Requires Terraform `~> 1.17`, the Azure CLI, access to the [state storage](https://github.com/grabreu/cloud/blob/main/docs/runbooks/create-state-storage.md), a [Cloudflare token](../docs/runbooks/create-cloudflare-token.md), the [Resend API key secret](../docs/runbooks/create-resend-api-key.md) and the [JWT signing key secret](../docs/runbooks/create-jwt-signing-key.md). Run the commands from the repository root.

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

## Run

Once:

```powershell
az login
$env:ARM_SUBSCRIPTION_ID = az account show --query id --output tsv
$env:CLOUDFLARE_API_TOKEN = Read-Host "Cloudflare token"
terraform -chdir=infra/envs/prd init
```

Then:

```powershell
terraform -chdir=infra/envs/prd plan
terraform -chdir=infra/envs/prd apply
```

## Commands

```bash
# checks
terraform fmt -check -recursive infra
terraform -chdir=infra/envs/prd init -backend=false
terraform -chdir=infra/envs/prd validate
```

## Deploy

Terraform is applied locally by a human; the state is in Azure Blob Storage (`welcome-mat-prd.tfstate` in the `tfstate` container of `stgrabreutfstateprdbrs`) and CI only runs fmt and validate.
