# Welcome Mat

[![API Pipeline](https://github.com/grabreu/welcome-mat/actions/workflows/api.yml/badge.svg?branch=main)](https://github.com/grabreu/welcome-mat/actions/workflows/api.yml)
[![Infra Pipeline](https://github.com/grabreu/welcome-mat/actions/workflows/infra.yml/badge.svg?branch=main)](https://github.com/grabreu/welcome-mat/actions/workflows/infra.yml)
[![License](https://img.shields.io/github/license/grabreu/welcome-mat)](LICENSE)

Passwordless sign-in and onboarding with ASP.NET Core Identity and JWT. A Flutter client is in progress.

API: <https://api.welcome-mat.grabreu.dev>

Docs: [`adr`](docs/adr), [`runbooks`](docs/runbooks).

## Architecture

```mermaid
flowchart LR
  client((Client)) -->|HTTPS| api[API<br/>.NET<br/>Azure Container Apps]
  api -->|managed identity| sql[(Azure SQL Database)]
  api -->|SMTP| resend[Resend]
  resend -->|sign-in code| client
  ci[GitHub Actions] -->|image| ghcr[(GHCR)]
  ghcr --> api
  ci -->|OIDC| api
```

| Component | Stack     | Path                         |
| --------- | --------- | ---------------------------- |
| API       | .NET      | [`apps/api`](apps/api)       |
| Mobile    | Flutter   | [`apps/mobile`](apps/mobile) |
| Infra     | Terraform | [`infra`](infra)             |

## License

Licensed under the [MIT License](LICENSE).
