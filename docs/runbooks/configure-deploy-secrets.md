# Configure the deploy secrets

> **Status:** tested on 2026-12-11

Once, after `terraform apply` creates the deploy identity `id-welcome-mat-cd-prd-brs` and before the first deploy. The deploy job logs in to Azure with it and reads three secrets from the `prd` environment.

## Steps

1. Set the three secrets in the `prd` environment of the repository:

   - `AZURE_CLIENT_ID`: the client ID of `id-welcome-mat-cd-prd-brs`.
   - `AZURE_TENANT_ID`: the tenant ID.
   - `AZURE_SUBSCRIPTION_ID`: the subscription ID.
