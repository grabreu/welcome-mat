# welcome-mat

[![api](https://github.com/grabreu/welcome-mat/actions/workflows/api.yml/badge.svg?branch=main)](https://github.com/grabreu/welcome-mat/actions/workflows/api.yml)
[![infra](https://github.com/grabreu/welcome-mat/actions/workflows/infra.yml/badge.svg?branch=main)](https://github.com/grabreu/welcome-mat/actions/workflows/infra.yml)
[![License](https://img.shields.io/github/license/grabreu/welcome-mat)](LICENSE)

Passwordless sign-in and onboarding with ASP.NET Core Identity, JWT and a Flutter client.

API: <https://api.welcome-mat.grabreu.dev>

## Architecture

```mermaid
flowchart LR
  client((Client)) -->|HTTPS| api[API<br/>.NET<br/>Azure Container Apps]
  ci[GitHub Actions] -->|image| ghcr[(GHCR)]
  ghcr --> api
  ci -->|OIDC| api
```

| Component | Stack     | Path                   |
| --------- | --------- | ---------------------- |
| API       | .NET      | [`apps/api`](apps/api) |
| Infra     | Terraform | [`infra`](infra)       |

Decisions are recorded in [`docs/adr`](docs/adr).

## License

Licensed under the [MIT License](LICENSE).
