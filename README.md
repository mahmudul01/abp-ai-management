# ABP Framework: Volo.Abp.AI sample (Angular, PostgreSQL)

This repository is the companion code for the article **[article.md](article.md)**: an ABP layered app that uses **Volo.Abp.AI** with an **Ollama** chat client, a small chat application service, and an **Angular** page that calls the conventional HTTP API. It also explains how the commercial **AI Management (Pro)** module relates to the same AI plumbing.

## Article

Read the full step-by-step article: **[article.md](article.md)**

## What's Inside

- **Volo.Abp.AI** on the application module with `AbpAIWorkspaceOptions` and an **OllamaSharp** `IChatClient`
- **AiAssistantAppService** using `IChatClient.GetResponseAsync` with permission checks
- **Angular** menu entry and `/ai-assistant` page posting to `/api/app/ai-assistant/chat`
- **PostgreSQL** EF Core host template (same as ABP `abp new` with `-dbms PostgreSQL`)
- **Permissions** `AiManagement.AiAssistant` / `AiManagement.AiAssistant.Chat` for gating the feature

## Project Structure

```
src/
+-- Acme.AiManagement.Domain.Shared
+-- Acme.AiManagement.Domain
+-- Acme.AiManagement.Application.Contracts   # IAiAssistantAppService, DTOs, permissions
+-- Acme.AiManagement.Application             # Volo.Abp.AI + OllamaSharp, app services
+-- Acme.AiManagement.EntityFrameworkCore
+-- Acme.AiManagement.HttpApi
+-- Acme.AiManagement.HttpApi.Host
+-- Acme.AiManagement.HttpApi.Client
+-- Acme.AiManagement.DbMigrator
angular/                                      # Angular UI (LeptonX Lite)
test/
```

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (10.x, matching the solution)
- [ABP CLI](https://abp.io/docs/latest/cli) (`dotnet tool install -g Volo.Abp.Studio.Cli`)
- [PostgreSQL](https://www.postgresql.org/) and a valid connection string
- [Node.js](https://nodejs.org/) LTS for the Angular app
- [Ollama](https://ollama.com/) if you run the default chat configuration (for example `ollama pull llama3.2`)

**Commercial feed:** This template references ABP **Pro** packages (Identity Pro, Account Pro, and so on). Restores expect your usual ABP commercial NuGet configuration, not only nuget.org.

**License file:** The repo keeps empty `appsettings.secrets.json` placeholders (`{}`). For local development, set `AbpLicenseCode` in those files to your value from the ABP account portal. Do not commit real license strings to a public fork.

## Getting Started

### 1. Connection string and user secrets

Update `src/Acme.AiManagement.HttpApi.Host/appsettings.json` (or user secrets) with your PostgreSQL connection string and, if needed, `AI:Ollama:Host` / `AI:Ollama:ChatModel`.

### 2. Build the backend

```bash
dotnet build
```

### 3. Migrate the database

```bash
cd src/Acme.AiManagement.DbMigrator
dotnet run
```

### 4. Run the HTTP API host

```bash
cd src/Acme.AiManagement.HttpApi.Host
dotnet run
```

### 5. Run Angular

```bash
cd angular
npm install
npm start
```

Open the Angular URL (default `http://localhost:4200`), sign in, grant **Use AI chat** (`AiManagement.AiAssistant.Chat`) to your role under **Identity** permissions, then open **AI assistant** in the menu.

Default tenant login from the template is often `admin` / `1q2w3E*` after a fresh migrate; adjust for your environment.

## Configuration

Ollama defaults:

```json
"AI": {
  "Ollama": {
    "Host": "http://localhost:11434",
    "ChatModel": "llama3.2"
  }
}
```

## License

This project is for learning. ABP Pro components follow [ABP licensing](https://abp.io/pricing). See also the [ABP Framework License](https://abp.io/license).
