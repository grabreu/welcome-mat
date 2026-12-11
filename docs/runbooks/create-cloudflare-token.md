# Create the Cloudflare API token

> **Status:** tested on 2026-12-11

Before the first `terraform apply`. Terraform manages the DNS records of `api.welcome-mat` on `grabreu.dev` and reads the token from the `CLOUDFLARE_API_TOKEN` environment variable (see Run in [`infra/README.md`](../../infra/README.md)).

## Steps

1. In the Cloudflare dashboard, create an API token with these permissions, limited to the `grabreu.dev` zone:

   - `DNS: Edit`
   - `Zone: Read`

2. Keep the token out of the repository. Terraform asks for it in the shell:

   ```powershell
   $env:CLOUDFLARE_API_TOKEN = Read-Host "Cloudflare token"
   ```
