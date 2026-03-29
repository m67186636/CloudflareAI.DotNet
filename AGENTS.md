# Repository Guidelines

## Project Structure & Module Organization
This repository contains a small .NET solution with three projects:

- `CloudflareAI/`: reusable client library for Cloudflare AI APIs. Key areas are `Models/` for DTOs and JSON converters, `Options/` for configuration, and `Services/` for API-facing services.
- `CloudflareAI.Demo/`: console host that wires up dependency injection and demonstrates model discovery and text generation.
- `CloudflareAI.Tests/`: xUnit tests for library behavior and response parsing.
- Root files: `CloudflareAI.slnx`, `Directory.Build.props`, and `Directory.Packages.props` define shared build and package settings.

## Build, Test, and Development Commands
Use the .NET CLI from the repository root.

- `dotnet restore CloudflareAI.slnx`: restore NuGet packages for the solution.
- `dotnet build CloudflareAI.slnx`: build library, demo, and tests.
- `dotnet test CloudflareAI.slnx`: run all tests.
- `dotnet test CloudflareAI.slnx --filter "FullyQualifiedName~RunServiceTests.TextGenerationAsync_ParsesSseFrames_WhenStreamingEnabled"`: run a single test.
- `dotnet run --project .\CloudflareAI.Demo\CloudflareAI.Demo.csproj`: run the demo host.

If the local environment does not have a writable CLI home, set `DOTNET_CLI_HOME` first, for example:

```powershell
$env:DOTNET_CLI_HOME = "$PWD\.dotnet-home"
```

## Coding Style & Naming Conventions
Follow existing C# style in the repository:

- 4-space indentation, file-scoped namespaces, nullable reference types enabled.
- Use `PascalCase` for public types/members and `camelCase` for locals/parameters.
- Keep DTOs in `Models/`, option/configuration types in `Options/`, and API services in `Services/`.
- Async method names should end with `Async`.
- Shared analyzer settings come from `Directory.Build.props`; keep builds warning-clean where practical.

## Testing Guidelines
- Test framework: xUnit.
- Place tests under `CloudflareAI.Tests/` and mirror library namespace structure.
- Prefer test names such as `TextGenerationAsync_ReturnsUsageMetadata`.
- Use `TestHttpMessageHandler` to mock HTTP/SSE responses.

## Commit & Pull Request Guidelines
Current history uses short, imperative commit subjects such as `Initialize` and `Initial commit`. Keep commits focused and use one concise subject line.

Pull requests should include:

- a brief summary of behavior changes,
- linked issues when applicable,
- notes for API, environment variable, or auth-file changes,
- demo output or request/response examples when changing runtime behavior.

## Configuration & Security
Do not commit real `CLOUDFLARE_ACCOUNT_ID`, `CLOUDFLARE_API_TOKEN`, `CLOUDFLARE_AUTH_EMAIL`, or `CLOUDFLARE_AUTH_KEY` values.

The library reads credentials from environment variables and may persist local auth data under `%USERPROFILE%\.cloudflare\auth.json`; treat that file as local-only developer state.
