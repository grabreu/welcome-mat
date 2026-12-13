# Create the Resend API key

> **Status:** tested on 2026-12-13

Once, before the `terraform apply` that configures e-mail. The API sends through [Resend](https://resend.com) from `mail.grabreu.dev`, whose DNS records live in [cloud](https://github.com/grabreu/cloud). It reads the key from the shared Key Vault, and Terraform does not create the value.

## Steps

1. In Resend, under **API Keys**, create a key named `welcome-mat` with **Sending access**, restricted to `mail.grabreu.dev`.

2. Store it in the vault:

   ```powershell
   az keyvault secret set --vault-name kv-grabreu-prd-brs --name welcome-mat-resend-api-key --value (Read-Host "Resend API key") --output none
   ```
