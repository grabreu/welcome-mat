# Create the JWT signing key

> **Status:** tested on 2026-12-14

Once, before the `terraform apply` that configures sign-in tokens. The API signs and validates its JWTs with this key. It reads it from the shared Key Vault, and Terraform does not create the value.

## Steps

1. Generate a random key and store it in the vault:

   ```powershell
   $bytes = New-Object byte[] 64; [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
   az keyvault secret set --vault-name kv-grabreu-prd-brs --name welcome-mat-jwt-signing-key --value ([Convert]::ToBase64String($bytes)) --output none
   ```
