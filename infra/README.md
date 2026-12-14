# infra

Infrastructure for welcome-mat. It runs on the shared environment from [cloud](https://github.com/grabreu/cloud).

Requires Terraform `~> 1.17`, the Azure CLI, access to the [state storage](https://github.com/grabreu/cloud/blob/main/docs/runbooks/create-state-storage.md), a Cloudflare token and the Resend API key and JWT signing key secrets (see [setup](../docs/runbooks/setup.md)). Run the commands from the repository root.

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

Terraform is applied locally by a human; CI only runs fmt and validate.
