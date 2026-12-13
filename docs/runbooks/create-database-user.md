# Create the database users

> **Status:** tested on 2026-12-13

Once, after `terraform apply` creates the database. Terraform cannot create users inside a database. The API identity reads and writes data; the deploy identity also changes the schema, to apply migrations. Run it signed in as the SQL Server administrator.

## Steps

1. Allow your IP on the server:

   ```powershell
   $ip = Invoke-RestMethod https://api.ipify.org
   az sql server firewall-rule create --resource-group rg-grabreu-prd-brs --server sql-grabreu-prd-brs --name temp-local --start-ip-address $ip --end-ip-address $ip
   ```

2. In the Azure portal, open `sqldb-welcome-mat`, then **Query editor**, and sign in with Microsoft Entra.

3. Run:

   ```sql
   CREATE USER [id-welcome-mat-api-prd-brs] FROM EXTERNAL PROVIDER;
   ALTER ROLE db_datareader ADD MEMBER [id-welcome-mat-api-prd-brs];
   ALTER ROLE db_datawriter ADD MEMBER [id-welcome-mat-api-prd-brs];

   CREATE USER [id-welcome-mat-cd-prd-brs] FROM EXTERNAL PROVIDER;
   ALTER ROLE db_ddladmin ADD MEMBER [id-welcome-mat-cd-prd-brs];
   ALTER ROLE db_datareader ADD MEMBER [id-welcome-mat-cd-prd-brs];
   ALTER ROLE db_datawriter ADD MEMBER [id-welcome-mat-cd-prd-brs];
   ```

4. Remove the rule:

   ```powershell
   az sql server firewall-rule delete --resource-group rg-grabreu-prd-brs --server sql-grabreu-prd-brs --name temp-local
   ```
