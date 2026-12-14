# Runbooks

Step-by-step procedures. One file per procedure, starting from [`template.md`](template.md).

| Runbook                                                    | When to use                                |
| ---------------------------------------------------------- | ------------------------------------------ |
| [create-cloudflare-token.md](create-cloudflare-token.md)   | Before the first apply                     |
| [create-resend-api-key.md](create-resend-api-key.md)       | Before the apply that configures e-mail    |
| [create-jwt-signing-key.md](create-jwt-signing-key.md)     | Before the apply that configures sign-in   |
| [create-database-user.md](create-database-user.md)         | Once, after the database is created        |
| [bind-certificate.md](bind-certificate.md)                 | Once, after the certificate is created     |
| [configure-deploy-secrets.md](configure-deploy-secrets.md) | Once, after the deploy identity is created |
