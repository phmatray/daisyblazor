---
id: 8
title: Publish to NuGet with trusted publishing
status: accepted
date: 2026-12-08
deciders:
- Philippe Matray
tags:
- subject:release
---

# Publish to NuGet with trusted publishing

## Context and Problem Statement

On 2026-07-27 `x402-dotnet` was found pushing to NuGet with an organisation API key its own workflow thought was neutralised. A workflow that publishes with `secrets.NUGET_API_KEY` is a key waiting to leak.

## Decision Outcome

A workflow that pushes to nuget.org declares `id-token: write` and uses `NuGet/login@`; no workflow references `secrets.NUGET_API_KEY`. A repository that publishes nothing to nuget.org is not judged.

```virgil
checks:
  - builtin: nuget-trusted-publishing
```

## Consequences

- Fix by replacing the stored key with `NuGet/login` and `permissions: id-token: write`, then deleting the secret.
- Organisation versus repository secret scopes and nuget.org package ownership are not read; they are deferred to v2.
