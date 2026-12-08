# AGENTS.md

Guidelines for AI coding agents working in this repository.
Humans: see [README.md](README.md).

## Project context

Passwordless sign-in and onboarding with ASP.NET Core Identity, JWT and a Flutter client.

| Path       | What             | Stack     |
| ---------- | ---------------- | --------- |
| `apps/api` | Backend API      | .NET      |
| `infra`    | Infrastructure   | Terraform |
| `docs/adr` | Decision records | Markdown  |

## Before you start

1. Read the README of the area you are changing.
2. Check `docs/adr` for decisions related to your change.

## Ground rules

- **Language:** all code, comments, docs, commit messages and PR descriptions in English.
- **Secrets:** never commit secrets, subscription IDs, tokens or `.tfstate` files.
- **Dependencies:** do not add new packages without a clear reason stated in the PR.
- **Decisions:** add an ADR for a new pattern.

## Do not

- Push directly to `main`, force-push, or rewrite history.
- Edit workflows in `.github/workflows` unless the task is about CI/CD.
- Edit accepted ADRs. Supersede them with a new ADR instead.

## Verifying changes

Run the checks in the README of each area you changed.

## Conventions

- Commits: [Conventional Commits](https://www.conventionalcommits.org) with the area as scope, e.g. `docs(api): update readme`.
- Branches: `<type>/<short-description>`, e.g. `docs/update-readme`.
- Docs: update the relevant README when behavior, commands or configuration change.
