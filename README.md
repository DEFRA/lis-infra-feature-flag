# lis-infra-feature-flag

Part of the Livestock Information Service (LIS), which lets livestock keepers, owners, agents and
delegates record and manage their animals.

This is the feature flag service. Other LIS services ask it whether a feature flag, or every flag in a group, is on
for a product and environment. It is a .NET 10 minimal API backed by PostgreSQL, with the schema managed by Liquibase.

Deployed on the Core Delivery Platform (CDP). See the
[CDP portal service page](https://portal.cdp-int.defra.cloud/services/lis-infra-feature-flag) for
environments, deployments, logs and metrics.

## Architecture

```text
LIS service (apps, be4fe, api) → this API → PostgreSQL
```

- Callers: other LIS services on CDP. This is an internal CDP service with no sign-in of its own.
- Authentication: every `/evaluate` endpoint needs an `x-api-key` header that matches `ServiceApiKey`, or it
  returns `400` (`missing_header` or `invalid_api_key`). `/health` is anonymous. Every `/evaluate` request also needs an
  `x-cdp-request-id` header (see [Correlation ID](#correlation-id)).
- Data store: PostgreSQL holds products, environments, feature groups, feature flags and their statuses. On CDP the
  service signs in to RDS with IAM authentication. The schema and seed data are in `changelog` and applied by Liquibase.

See [HUB-ARCHITECTURE.md](https://github.com/DEFRA/lis-dev/blob/main/HUB-ARCHITECTURE.md) for the hub and spoke design.

### Structure

- `src/Api` is the application: endpoints, filters, middleware and exception handling
- `src/Services` holds the flag evaluation logic
- `src/Repositories` holds the data access for flag statuses
- `src/Database` holds the EF Core `DbContext`s, entities and PostgreSQL connection set-up (including IAM tokens)
- `src/Models` holds the request, validator and response models
- `tests/*.Tests` hold the unit tests for each project. `tests/Database.PostgreSQL.Tests` uses Testcontainers
- `tests/Endpoints` holds `.http` requests for every endpoint (see [Running tests](#running-tests))
- `changelog` holds the Liquibase changelog, schema and seed data
- `compose.yml` starts PostgreSQL, applies the changelog and runs this API

### Endpoints

Paths under `/evaluate` need the `x-api-key`, `x-cdp-request-id`, `product-name` and `environment-name` headers.

| Method and path | Purpose |
|---|---|
| `GET /health` | Health check |
| `GET /evaluate/{groupName}` | Status of every flag in the group for the product and environment |
| `GET /evaluate/{groupName}/{flagName}` | Status of one flag in the group for the product and environment |

Errors use problem details. Header errors use `{"error": {"code": ..., "message": ...}}`.

### Correlation ID

Every `/evaluate` endpoint needs a single `x-cdp-request-id` header, as set out in the
[Correlation ID standard](https://eaflood.atlassian.net/wiki/spaces/LDD/pages/6438093586/Correlation+ID+standard).
Without it the request is rejected with `400` and `"code": "missing_header"`. When calling the API by hand, send your
own, for example `-H 'x-cdp-request-id: local-test-1'`.

## Prerequisites

- The .NET SDK named in `global.json` (10.0.100 or later; check with `dotnet --version`)
- Docker with Docker Compose (for PostgreSQL and the database tests)

## Setup

### Development

```bash
dotnet restore infra-feature-flag.slnx
dotnet build infra-feature-flag.slnx
```

There is no `.env` file. Configuration comes from `appsettings.json`, `appsettings.<Environment>.json` and
environment variables, in that order (see [Configuration](#configuration)). The `Development` launch profile in
`src/Api/Properties/launchSettings.json` and `appsettings.Development.json` set the values needed to run on the host.

### Test

There are no tools to install beyond the .NET SDK. `tests/Database.PostgreSQL.Tests` starts PostgreSQL with
Testcontainers, so Docker must be running.

## Running standalone

Start PostgreSQL and apply the Liquibase changelog, then run the API on the host:

```bash
docker compose up -d liquibase      # starts postgres too and waits for it
dotnet run --project src/Api --launch-profile Development   # http://localhost:8085
```

To run this API, PostgreSQL and Liquibase together in containers:

```bash
docker compose up --build
```

This publishes the API on <http://localhost:8085>. See [changelog/Readme.md](changelog/Readme.md) for working with
the Liquibase changelog.

### Configuration

Settings are in `src/Api/appsettings.json`, with `appsettings.Development.json` for local use. Each setting can be
overridden by an environment variable, with `__` in place of `:`. Values marked secret must be set as secrets in
the CDP portal for every deployed environment.

| Variable | Description | Required | Default |
|---|---|---|---|
| `ASPNETCORE_ENVIRONMENT` | Selects `appsettings.<Environment>.json` | no | `Production` |
| `ASPNETCORE_URLS` | Address and port to bind. The container sets `http://+:8085` | no | .NET default |
| `ServiceApiKey` | Secret. Key callers must send as `x-api-key`. The API does not start without it | yes | none (`test` in Development) |
| `ConnectionStrings__PostgresConnection` | Read-write PostgreSQL connection string | yes | none (local postgres in Development) |
| `ConnectionStrings__ReadOnlyPostgresConnection` | Read-only PostgreSQL connection string | yes | none (local postgres in Development) |
| `PostgresConfiguration__UseIamAuthentication` | Sign in to RDS with an IAM token in place of a password | no | `false` |
| `AWS__Region` | AWS region used for IAM tokens | no | `eu-west-2` |
| `AllowedHosts` | ASP.NET allowed hosts | no | `*` |
| `Serilog__MinimumLevel__Default` | Log level | no | `Information` |

On CDP, logs go to the console in Elastic Common Schema format.

## Running tests

```bash
dotnet test infra-feature-flag.slnx      # unit and database tests (needs Docker)
dotnet format infra-feature-flag.slnx    # format the code; the build also runs StyleCop and Sonar analysers
```

### Endpoint requests (`tests/Endpoints`)

`tests/Endpoints` holds JetBrains HTTP client requests, with asserts, grouped by area (`health`, `evaluate`).
`security/Security.http` checks that a missing or wrong `x-api-key` and a missing `x-cdp-request-id` are rejected.
Run them from the IDE or with `ijhttp`:

```bash
cd tests/Endpoints
ijhttp --env-file http-client.env.json --env local health/Health.http evaluate/Evaluate.http security/Security.http
```

- `local` expects this API on 8085, the port of the `Development` launch profile, and PostgreSQL on 5432.
- The group and flag used by `evaluate/Evaluate.http` come from the `testcontainer` seed. To load it locally, run
  Liquibase with `--context-filter=default,testcontainer`.

## Monitoring

- Health check: `GET /health` returns `{"status":"ok"}`. It shows the API is running and does not call PostgreSQL.
- Logs: OpenSearch dashboard per environment, linked from the [CDP portal service page](https://portal.cdp-int.defra.cloud/services/lis-infra-feature-flag) under Logs
- Metrics: Grafana dashboard per environment, linked from the [CDP portal service page](https://portal.cdp-int.defra.cloud/services/lis-infra-feature-flag) under Metrics

## Pipelines

Build, versioning and publishing run in GitHub Actions (`.github/workflows`) using the shared composite actions from
[lis-github-actions](https://github.com/DEFRA/lis-github-actions):

- **Pull request to `main`**: version, build, test and smoke test, Sonar analysis
- **Push to a `feature/` or `hotfix/` branch**: prerelease build and test, Sonar analysis, then a prerelease tag if the quality gate passes
- **Merge to `main`**: build and test, Sonar analysis, then a release tag if the quality gate passes
- **Release tag pushed**: publish the container image and the Liquibase migrations to CDP

Versions come from git tags (SemVer). The `Dockerfile` publishes the API; tests run in CI, not in the image build,
because the database tests need Docker.

## Branching policy

The repo uses mainline development. Branch from `main` and name the branch:

- `feature/LREG-<ticket>-<short-kebab-description>`
- `hotfix/LREG-<ticket>-<short-kebab-description>`

`LREG` must be uppercase, because the GitHub ruleset rejects other branch names. Rebase onto `main`
rather than merging `main` in. Incomplete work goes behind a feature flag.

## Contributing to this project

- Follow the [Defra software development standards](https://github.com/DEFRA/software-development-standards).
- Before you push, run `dotnet format infra-feature-flag.slnx` and `dotnet test infra-feature-flag.slnx`. Fix StyleCop and Sonar warnings rather than suppress them.
- Open a pull request against `main` using the PR template. CI must pass and the Sonar quality gate must be green before merge.

## Licence

THIS INFORMATION IS LICENSED UNDER THE CONDITIONS OF THE OPEN GOVERNMENT LICENCE found at:

<http://www.nationalarchives.gov.uk/doc/open-government-licence/version/3>

The following attribution statement MUST be cited in your products and applications when using this information.

> Contains public sector information licensed under the Open Government licence v3

### About the licence

The Open Government Licence (OGL) was developed by the Controller of His Majesty's Stationery Office (HMSO) to enable information providers in the public sector to license the use and re-use of their information under a common open licence.

It is designed to encourage use and re-use of information freely and flexibly, with only a few conditions.
