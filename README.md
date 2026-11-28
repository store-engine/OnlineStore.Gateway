# OnlineStore.Gateway

## Build and test

```bash
dotnet restore OnlineStore.Gateway.sln
dotnet build OnlineStore.Gateway.sln --configuration Release --no-restore
dotnet test OnlineStore.Gateway.sln --configuration Release
```

## Test projects

- `tests/OnlineStore.Gateway.Api.UnitTests` (unit tests)
- `tests/OnlineStore.Gateway.Api.IntegrationTests` (integration tests)

## Test commands

```bash
dotnet test tests/OnlineStore.Gateway.Api.UnitTests/OnlineStore.Gateway.Api.UnitTests.csproj
dotnet test tests/OnlineStore.Gateway.Api.IntegrationTests/OnlineStore.Gateway.Api.IntegrationTests.csproj
dotnet test OnlineStore.Gateway.sln
```