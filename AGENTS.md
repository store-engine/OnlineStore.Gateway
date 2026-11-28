# OnlineStore.Gateway Agent Guide

## Project Shape

- Solution: [OnlineStore.Gateway.sln](OnlineStore.Gateway.sln)
- Main app: [app/OnlineStore.Gateway.Api/OnlineStore.Gateway.Api.csproj](app/OnlineStore.Gateway.Api/OnlineStore.Gateway.Api.csproj)
- Stack: ASP.NET Core on .NET 8, HotChocolate schema stitching, Docker Compose
- Central package versions live in [Directory.Packages.props](Directory.Packages.props)

## Working Rules

- Prefer changes inside `app/OnlineStore.Gateway.Api` unless the task is explicitly about solution, Docker, or CI behavior.
- Treat this service as a GraphQL gateway, not a CRUD API. Most behavior is wiring remote schemas and gateway middleware rather than defining local resolvers.
- Keep edits small and preserve the existing minimal-hosting style in [app/OnlineStore.Gateway.Api/Program.cs](app/OnlineStore.Gateway.Api/Program.cs).
- When adding packages, update the reference in the project file and the version in [Directory.Packages.props](Directory.Packages.props).
- Do not remove checked-in generated output under `publish/`, `bin/`, or `obj/` unless the user explicitly asks for cleanup.

## Key Files

- [app/OnlineStore.Gateway.Api/Program.cs](app/OnlineStore.Gateway.Api/Program.cs): startup, CORS, GraphQL endpoint, remote schema registration
- [app/OnlineStore.Gateway.Api/service-configs.json](app/OnlineStore.Gateway.Api/service-configs.json): stitched service list and optional schema extension files
- [app/OnlineStore.Gateway.Api/Properties/launchSettings.json](app/OnlineStore.Gateway.Api/Properties/launchSettings.json): local environment variable defaults for downstream services
- [docker-compose.yml](docker-compose.yml): Docker run shape and container environment variables
- [app/Dockerfile](app/Dockerfile) and [app/OnlineStore.Gateway.Api/Dockerfile](app/OnlineStore.Gateway.Api/Dockerfile): build and runtime container paths differ
- [README.md](README.md): currently minimal; do not assume it documents workflows
- [.github/workflows/manual_build.yaml](.github/workflows/manual_build.yaml): concrete CI restore/build/image commands

## Build And Validation

- Restore: `dotnet restore app/OnlineStore.Gateway.Api/OnlineStore.Gateway.Api.csproj`
- Build: `dotnet build app/OnlineStore.Gateway.Api/OnlineStore.Gateway.Api.csproj --configuration Release --no-restore`
- Unit tests: `dotnet test tests/OnlineStore.Gateway.Api.UnitTests/OnlineStore.Gateway.Api.UnitTests.csproj`
- Integration tests: `dotnet test tests/OnlineStore.Gateway.Api.IntegrationTests/OnlineStore.Gateway.Api.IntegrationTests.csproj`
- Local run: `dotnet run --project app/OnlineStore.Gateway.Api/OnlineStore.Gateway.Api.csproj`
- Docker compose: `docker compose up --build`
- Use the narrowest validation that matches the change.

## Runtime Assumptions

- The gateway serves GraphQL at `/gateway/graphql`.
- Remote schema URLs come from environment variables, not from `service-configs.json`.
- Required downstream variables are `AUTH_SERVICE_URL`, `PRODUCT_SERVICE_URL`, `MANAGER_SERVICE_URL`, `ORDER_SERVICE_URL`, and `CORS_ORIGINS`.
- `service-configs.json` is read from the app working directory and still contains comments, so it is parsed through Newtonsoft.Json rather than `System.Text.Json`.
- Product stitching currently depends on [app/OnlineStore.Gateway.Api/Schemas/Stitching_products.graphql](app/OnlineStore.Gateway.Api/Schemas/Stitching_products.graphql) being copied to output.

## Common Pitfalls

- If the gateway starts but stitched services fail, check missing environment variables before changing schema registration logic.
- When modifying Docker behavior, verify which Dockerfile is actually used. `docker-compose.yml` points at `app/OnlineStore.Gateway.Api/Dockerfile`, while CI also builds from that folder.
- The root [app/Dockerfile](app/Dockerfile) appears to target a different build flow and should not be treated as the default path without confirming the task.
- `launchSettings.json` mentions `swagger`, but the app maps GraphQL in [app/OnlineStore.Gateway.Api/Program.cs](app/OnlineStore.Gateway.Api/Program.cs); do not assume Swagger is configured.

## Related Docs

- CI build example: [.github/workflows/manual_build.yaml](.github/workflows/manual_build.yaml)
- Compose entry point: [docker-compose.yml](docker-compose.yml)
