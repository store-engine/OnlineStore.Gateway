---
applyTo: "app/OnlineStore.Gateway.Api/**/*.{cs,json,graphql},app/OnlineStore.Gateway.Api/Dockerfile,docker-compose*.yml"
description: "Use when editing the OnlineStore GraphQL gateway, its service wiring, schema stitching config, or Docker runtime settings. Covers remote schema registration, environment-variable based downstream URLs, and GraphQL endpoint expectations."
---

# Gateway API Guidance

- Preserve the current gateway shape: downstream services are declared in `service-configs.json`, then completed with environment variables in `Program.cs`.
- Prefer fixing gateway composition in `Program.cs` or `service-configs.json` before introducing new abstractions.
- Keep the public GraphQL route at `/gateway/graphql` unless the task explicitly changes clients or deployment assumptions.
- When adding a stitched service, update both `service-configs.json` and the environment variables expected in `Program.cs`.
- If a service needs schema extensions, add the `.graphql` file under `Schemas/` and ensure it is copied to output if the project file does not already cover it.
- Treat commented JSON in `service-configs.json` as intentional. Do not rewrite the file into strict JSON unless the task requires changing the parser too.
- For local debugging, mirror the variable names already used in `Properties/launchSettings.json`.
- For container changes, keep `docker-compose.yml` environment variables aligned with the app's runtime expectations.