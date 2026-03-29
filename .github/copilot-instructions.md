# Cloudflare AI .NET SDK - Copilot Instructions

## Build, Test, and Run Commands

All commands should be run from the repository root.

### Building
```powershell
# Restore packages for the entire solution
dotnet restore CloudflareAI.slnx

# Build all projects
dotnet build CloudflareAI.slnx

# Build a specific project
dotnet build .\CloudflareAI\CloudflareAI.csproj
dotnet build .\CloudflareAI.Demo\CloudflareAI.Demo.csproj
```

### Testing
```powershell
# Run all tests
dotnet test CloudflareAI.slnx

# Run a single test by filter
dotnet test CloudflareAI.slnx --filter "FullyQualifiedName~TextGenerationAsync_ReturnsSingleJsonResponse"

# Run tests with detailed output
dotnet test CloudflareAI.slnx --logger "console;verbosity=detailed"
```

### Running the Demo
```powershell
# Set required environment variables first
$env:CLOUDFLARE_ACCOUNT_ID = "your-account-id"
$env:CLOUDFLARE_API_TOKEN = "your-api-token"
$env:CLOUDFLARE_MODEL = "@cf/meta/llama-3.3-70b-instruct-fp8-fast"  # Optional
$env:DOTNET_CLI_HOME = "$PWD\.dotnet-home"  # If home directory not writable

# Run the demo
dotnet run --project .\CloudflareAI.Demo\CloudflareAI.Demo.csproj
```

## High-Level Architecture

### Credential Resolution Flow
The library resolves Cloudflare credentials in this order:
1. **Environment variables** (highest priority): `CLOUDFLARE_ACCOUNT_ID`, `CLOUDFLARE_API_TOKEN`, `CLOUDFLARE_AUTH_EMAIL`, `CLOUDFLARE_AUTH_KEY`
2. **Local auth file** (`%USERPROFILE%\.cloudflare\auth.json`): Read if environment variables incomplete
3. **Auto-persist**: If credentials found in environment but auth file missing, creates the file automatically

This two-way sync means credentials can be managed either through environment variables or the auth file, and the library keeps them in sync.

### Service Architecture
- **`CloudflareClient`**: Base HTTP client configured with authentication headers (Bearer token or X-Auth-Email/X-Auth-Key)
- **`CloudflareApiServiceBase`**: Abstract base for API services, provides `PostAsync<T>` for JSON responses and `StreamEventPostAsync` for SSE
- **`IModelService`** / `ModelService`: Model discovery and metadata retrieval
- **`IRunService`** / `RunService`: Text generation with support for both JSON and streaming SSE responses
- **DI Registration**: `AddCloudflareAI()` extension method registers all services, resolves credentials, and configures `HttpClient` via factory

### Multi-Target Framework Support
The library targets `net8.0`, `net9.0`, and `net10.0` to support multiple .NET versions. The demo and tests target only `net8.0` for simplicity.

### JSON & SSE Handling
- **Unified error handling**: Both success and error responses use the same `CloudflareResponse<T>` wrapper
- **Streaming**: SSE events are parsed line-by-line; each `data:` line is deserialized as `CloudflareTextGenerationResult`
- **Forward compatibility**: JSON converters for model metadata ignore unknown properties and task types, preventing breaking changes when Cloudflare adds new fields

## Key Conventions

### Project Structure
- **`CloudflareAI/`**: SDK library
  - `Models/`: DTOs for requests/responses, JSON converters
  - `Options/`: Configuration types (`CloudflareOptions`)
  - `Services/`: API service implementations (`ModelService`, `RunService`)
  - Root: DI registration (`ServiceCollectionExtensions.cs`), HTTP client setup (`CloudflareClient.cs`)
- **`CloudflareAI.Demo/`**: Console app demonstrating SDK usage
- **`CloudflareAI.Tests/`**: xUnit tests (flat structure, mirrors library namespace)

### Code Style
- **Namespaces**: File-scoped namespaces (`namespace CloudflareAI;`)
- **Nullable reference types**: Enabled globally via `Directory.Build.props`
- **Naming**: `PascalCase` for public members, `camelCase` for locals/parameters, async methods end with `Async`
- **Indentation**: 4 spaces (not tabs)
- **Documentation**: XML doc comments for public APIs (CS1591 warning suppressed in library project)

### Testing Patterns
- **Test framework**: xUnit with `Microsoft.NET.Test.Sdk`
- **Test naming**: `MethodName_Behavior_Condition` (e.g., `TextGenerationAsync_ReturnsSingleJsonResponse_WhenStreamingDisabled`)
- **Mocking HTTP**: Custom `TestHttpMessageHandler` for faking HTTP responses
- **Test project structure**: Flat file structure under `CloudflareAI.Tests/`, using same namespace as library

### Environment Configuration
- **Never commit** real credentials to source control
- **Auth file location**: `%USERPROFILE%\.cloudflare\auth.json` (treat as local developer state)
- **Model selection**: Demo auto-selects a model if `CLOUDFLARE_MODEL` not set (prefers function-calling support + large context window)

### Package Management
Uses **Central Package Management** (CPM) via `Directory.Packages.props`:
- All package versions defined centrally, referenced without version in `.csproj` files
- `Microsoft.Extensions.*` packages share a single version variable: `$(MicrosoftExtensionsPackageVersion)`

### Build Configuration
Shared settings in `Directory.Build.props`:
- Latest C# language version
- Code analysis enabled with `EnforceCodeStyleInBuild`
- Warnings not treated as errors (for flexibility during development)

## Notes on External Dependencies
- **No HTTP mocking library**: Tests use a custom `TestHttpMessageHandler` instead of third-party mocking frameworks
- **Minimal dependencies**: Only Microsoft.Extensions packages (Configuration, Http, Hosting, Options) and System.Text.Json
- **No linting tools**: Relies on built-in .NET analyzers configured via `Directory.Build.props`
