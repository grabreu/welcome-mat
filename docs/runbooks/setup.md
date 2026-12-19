# Set up the infrastructure

> **Status:** tested on 2026-12-11 to 2026-12-14

Once, to take the project from nothing to a deployable API. Follow the steps in order. Terraform does not create the secret values, the database users, the certificate binding, the deploy secrets or the SonarQube Cloud project.

## Steps

### Before the first apply

1. In the Cloudflare dashboard, create an API token with these permissions, limited to the `grabreu.dev` zone. Keep it out of the repository: Terraform reads it from `CLOUDFLARE_API_TOKEN` (see Run in [`infra/README.md`](../../infra/README.md)).

   - `DNS: Edit`
   - `Zone: Read`

2. In Resend, under **API Keys**, create a key named `welcome-mat` with **Sending access**, restricted to `notify.grabreu.dev`, whose DNS records live in [cloud](https://github.com/grabreu/cloud). Store it in the shared Key Vault:

   ```powershell
   az keyvault secret set --vault-name kv-grabreu-prd-brs --name welcome-mat-resend-api-key --value (Read-Host "Resend API key") --output none
   ```

3. Generate the key that signs and validates the JWTs and store it in the vault:

   ```powershell
   $bytes = New-Object byte[] 64; [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
   az keyvault secret set --vault-name kv-grabreu-prd-brs --name welcome-mat-jwt-signing-key --value ([Convert]::ToBase64String($bytes)) --output none
   ```

4. Apply Terraform (see Run in [`infra/README.md`](../../infra/README.md)).

### Database users

The API identity reads and writes data; the deploy identity also changes the schema, to apply migrations. Run these signed in as the SQL Server administrator.

5. Allow your IP on the server:

   ```powershell
   $ip = Invoke-RestMethod https://api.ipify.org
   az sql server firewall-rule create --resource-group rg-grabreu-prd-brs --server sql-grabreu-prd-brs --name temp-local --start-ip-address $ip --end-ip-address $ip
   ```

6. In the Azure portal, open `sqldb-welcome-mat`, then **Query editor**, sign in with Microsoft Entra and run:

   ```sql
   CREATE USER [id-welcome-mat-api-prd-brs] FROM EXTERNAL PROVIDER;
   ALTER ROLE db_datareader ADD MEMBER [id-welcome-mat-api-prd-brs];
   ALTER ROLE db_datawriter ADD MEMBER [id-welcome-mat-api-prd-brs];

   CREATE USER [id-welcome-mat-cd-prd-brs] FROM EXTERNAL PROVIDER;
   ALTER ROLE db_ddladmin ADD MEMBER [id-welcome-mat-cd-prd-brs];
   ALTER ROLE db_datareader ADD MEMBER [id-welcome-mat-cd-prd-brs];
   ALTER ROLE db_datawriter ADD MEMBER [id-welcome-mat-cd-prd-brs];
   ```

7. Remove the rule:

   ```powershell
   az sql server firewall-rule delete --resource-group rg-grabreu-prd-brs --server sql-grabreu-prd-brs --name temp-local
   ```

### Certificate

Terraform cannot bind the managed certificate to the custom domain ([provider issue](https://github.com/hashicorp/terraform-provider-azurerm/issues/27362)).

8. Bind it to the hostname:

   ```powershell
   az containerapp hostname bind --hostname api.welcome-mat.grabreu.dev --resource-group rg-welcome-mat-prd-brs --name ca-welcome-mat-api-prd-brs --environment (az containerapp env show --name cae-grabreu-prd-brs --resource-group rg-grabreu-prd-brs --query id --output tsv) --certificate cert-welcome-mat-api-prd-brs --validation-method CNAME
   ```

### Deploy secrets

9. Before the first deploy, set the secrets the deploy job logs in with, in the `prd` environment of the repository:

   ```powershell
   gh secret set AZURE_CLIENT_ID --env prd --body (az identity show --name id-welcome-mat-cd-prd-brs --resource-group rg-welcome-mat-prd-brs --query clientId --output tsv)
   gh secret set AZURE_TENANT_ID --env prd --body (az account show --query tenantId --output tsv)
   gh secret set AZURE_SUBSCRIPTION_ID --env prd --body (az account show --query id --output tsv)
   ```

### SonarQube Cloud

The API build sends its analysis there and fails without the token.

10. In [SonarQube Cloud](https://sonarcloud.io), in the `grabreu` organization, create the project from the repository as a monorepo, with the key `grabreu_welcome-mat_api`. Under **Administration**, **Analysis Method**, turn **Automatic Analysis** off.

11. Under **My Account**, **Security**, generate a token, then set it in the repository for GitHub Actions and for Dependabot (each command asks for the value):

    ```powershell
    gh secret set SONAR_TOKEN -R grabreu/welcome-mat
    gh secret set SONAR_TOKEN -R grabreu/welcome-mat -a dependabot
    ```
