# Integrating AI into ABP Framework Applications with Volo.Abp.AI and the AI Management Module

## Introduction

Modern line-of-business apps often need generative AI for summaries, support, or internal tools. ABP Framework gives you a clear split: the open source **Volo.Abp.AI** package wires **Microsoft.Extensions.AI** into your modules, while the commercial **AI Management (Pro)** module layers workspaces, admin UI, MCP servers, and optional RAG on top of the same plumbing. That combination matters when you want code that resolves `IChatClient` today and an operations-friendly way to change models and prompts later without redeploying.

This article walks through a layered **Angular** host with **PostgreSQL**, adds **Volo.Abp.AI** with an **Ollama** chat client (the same pattern shown in the official docs), exposes a small application service over the conventional HTTP API, and finishes with an Angular page that calls it. You will also see how **AI Management** fits in when you have an ABP commercial license and NuGet feed access, including why `abp add-module Volo.AIManagement` is not something you can complete from the public NuGet gallery alone.

---

## Step 1 - Enable Volo.Abp.AI and configure the default workspace

**Volo.Abp.AI** integrates with **Microsoft.Extensions.AI** so your services depend on `IChatClient` instead of a specific vendor SDK. Workspace options must be set in `PreConfigureServices` using `PreConfigure<AbpAIWorkspaceOptions>`, before the chat client is registered. The default workspace is enough for a single-model setup; named workspaces use a marker type and `[WorkspaceName]` when you outgrow one configuration.

This sample mirrors the documentation pattern with **OllamaSharp**: a local Ollama server hosts the model, which is ideal for repeatable demos and CI-friendly smoke tests. For OpenAI or Azure OpenAI-compatible endpoints, you would add **Microsoft.Extensions.AI.OpenAI** (and the matching **OpenAI** client version) and build the client in the same `ConfigureChatClient` callback, or adopt **Volo.AIManagement.OpenAI** when you use the Pro module.

```csharp
// File: src/Acme.AiManagement.Application/AiManagementApplicationModule.cs
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OllamaSharp;
using Volo.Abp.AI;
using Volo.Abp.Modularity;

// ... other using and [DependsOn] including typeof(AbpAIModule)

public class AiManagementApplicationModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        PreConfigure<AbpAIWorkspaceOptions>(options =>
        {
            options.Workspaces.ConfigureDefault(configuration =>
            {
                configuration.ConfigureChatClient(chatClientConfiguration =>
                {
                    chatClientConfiguration.Builder = new ChatClientBuilder(sp =>
                    {
                        var cfg = sp.GetRequiredService<IConfiguration>();
                        var host = cfg["AI:Ollama:Host"] ?? "http://localhost:11434";
                        var model = cfg["AI:Ollama:ChatModel"] ?? "llama3.2";
                        return new OllamaApiClient(host, model);
                    });
                });
            });
        });
    }
}
```

The `ChatClientBuilder` factory receives `IServiceProvider`, so you can also inject options types or secrets resolved from **IConfiguration**, user secrets, or environment variables. Keeping provider-specific types inside this callback avoids leaking Ollama or OpenAI types into your domain layer.

> **Note:** Pull the model you configure (for example `ollama pull llama3.2`) before testing chat. ABP does not start Ollama for you.

Host configuration lives next to the rest of your ASP.NET Core settings:

```json
// File: src/Acme.AiManagement.HttpApi.Host/appsettings.json (excerpt)
"AI": {
  "Ollama": {
    "Host": "http://localhost:11434",
    "ChatModel": "llama3.2"
  }
}
```

---

## Step 2 - Application contracts: DTOs and a chat application service interface

The API surface stays in **Application.Contracts**: small input and output DTOs plus `IAiAssistantAppService` inheriting `IApplicationService`. ABP turns this into a conventional route under `/api/app/...` with no hand-written controller in **HttpApi** for this feature.

```csharp
// File: src/Acme.AiManagement.Application.Contracts/AiAssistant/AiChatRequestDto.cs
using System.ComponentModel.DataAnnotations;

namespace Acme.AiManagement.AiAssistant;

public class AiChatRequestDto
{
    [Required]
    [StringLength(8000)]
    public string Message { get; set; } = string.Empty;
}
```

```csharp
// File: src/Acme.AiManagement.Application.Contracts/AiAssistant/AiChatResponseDto.cs
namespace Acme.AiManagement.AiAssistant;

public class AiChatResponseDto
{
    public string Reply { get; set; } = string.Empty;
}
```

```csharp
// File: src/Acme.AiManagement.Application.Contracts/AiAssistant/IAiAssistantAppService.cs
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Acme.AiManagement.AiAssistant;

public interface IAiAssistantAppService : IApplicationService
{
    Task<AiChatResponseDto> ChatAsync(AiChatRequestDto input);
}
```

DTOs stay focused on transport. Longer conversations would introduce message history types or streaming contracts; this sample keeps a single user turn for clarity.

---

## Step 3 - Application layer: resolve IChatClient and enforce permissions

The implementation injects `IChatClient` from **Microsoft.Extensions.AI** and calls `GetResponseAsync`. Permissions are checked with `IPermissionChecker` so the rule is explicit and testable. `AbpAuthorizationException` surfaces a clear failure when a role does not grant chat.

```csharp
// File: src/Acme.AiManagement.Application/AiAssistant/AiAssistantAppService.cs
using System.Threading.Tasks;
using Acme.AiManagement.Permissions;
using Microsoft.Extensions.AI;
using Volo.Abp.Application.Services;
using Volo.Abp.Authorization;
using Volo.Abp.Authorization.Permissions;

namespace Acme.AiManagement.AiAssistant;

public class AiAssistantAppService : ApplicationService, IAiAssistantAppService
{
    private readonly IChatClient _chatClient;
    private readonly IPermissionChecker _permissionChecker;

    public AiAssistantAppService(IChatClient chatClient, IPermissionChecker permissionChecker)
    {
        _chatClient = chatClient;
        _permissionChecker = permissionChecker;
    }

    public virtual async Task<AiChatResponseDto> ChatAsync(AiChatRequestDto input)
    {
        if (!await _permissionChecker.IsGrantedAsync(AiManagementPermissions.AiAssistant.Chat))
        {
            throw new AbpAuthorizationException(
                $"Permission not granted: {AiManagementPermissions.AiAssistant.Chat}");
        }

        var response = await _chatClient.GetResponseAsync(input.Message);
        return new AiChatResponseDto { Reply = response.Text };
    }
}
```

You register **Volo.Abp.AI** on the **Application** project and add **OllamaSharp** there so the chat builder stays next to the only layer that should reference the provider SDK.

> **Note:** Grant **AiManagement.AiAssistant.Chat** to roles that should use the UI (for example the `admin` role under Identity permissions). Until you do, the API returns authorization failures even when Ollama is healthy.

---

## Step 4 - Permissions and localization

Feature permissions belong in **Application.Contracts** with a `PermissionDefinitionProvider`. The parent **AiAssistant** group makes room for future child permissions (streaming, tool use, rate limits) without renaming constants.

```csharp
// File: src/Acme.AiManagement.Application.Contracts/Permissions/AiManagementPermissions.cs (excerpt)
public static class AiAssistant
{
    public const string Default = GroupName + ".AiAssistant";
    public const string Chat = Default + ".Chat";
}
```

```csharp
// File: src/Acme.AiManagement.Application.Contracts/Permissions/AiManagementPermissionDefinitionProvider.cs (excerpt)
var aiAssistant = myGroup.AddPermission(AiManagementPermissions.AiAssistant.Default, L("Permission:AiAssistant"), MultiTenancySides.Both);
aiAssistant.AddChild(AiManagementPermissions.AiAssistant.Chat, L("Permission:AiAssistant.Chat"));
```

Matching English strings live under **Domain.Shared** localization JSON so the permission names render cleanly in the Angular shell.

---

## Step 5 - Angular: route, menu, and RestService call

The Angular app adds a lazy **AiAssistantComponent**, guards it with `authGuard` and `permissionGuard`, and passes `requiredPolicy` so only users with chat permission see the page. The sidebar entry in `route.provider.ts` uses the same policy for consistency with other LeptonX Lite menu items.

The component uses `RestService` from **@abp/ng.core** to `POST` a body to `/api/app/ai-assistant/chat`. That path follows dynamic HTTP API rules for `IAiAssistantAppService.ChatAsync`.

```typescript
// File: angular/src/app/ai-assistant/ai-assistant.component.ts (excerpt)
this.rest
  .request<{ message: string }, { reply: string }>(
    {
      method: 'POST',
      url: '/api/app/ai-assistant/chat',
      body: { message: this.message },
    },
    { apiName: 'Default' },
  )
```

Templates use `abpLocalization` for labels tied to **AiManagement** resource keys (`Menu:AiAssistant`, `Message`, `Send`, and so on).

---

## Step 6 - Where the AI Management (Pro) module fits

**AI Management** is documented as a **Team license or higher** module. It installs with `abp add-module Volo.AIManagement` when your machine resolves the commercial **Volo.AIManagement.\*** packages from your licensed feed. Those packages are not published to the public NuGet.org gallery, so a plain `abp add-module` against only nuget.org fails with **NU1101** for `Volo.AIManagement.Application.Contracts` and related IDs.

Once installed, the module gives you:

- Workspace records editable from the UI (provider, model, keys, system prompt, temperature, optional RAG settings).
- Built-in workspace chat pages and optional workspace-scoped data sources.
- MCP server registration for tool calling from chat.

**Volo.Abp.AI** remains the programming model your application code uses (`IChatClient`, workspace types); **AI Management** governs how non-developers maintain those workspaces at runtime. For Angular, the documentation describes `provideAIManagementConfig()` style integration when you add the Pro UI packages.

---

## Conclusion

You now have an ABP **10.1.x** layered solution on **PostgreSQL** with **Angular** UI, **Volo.Abp.AI** registered on the application module, an **Ollama**-backed default workspace, a permissioned application service exposing chat over the conventional API, and an Angular screen that exercises the flow. The same extension points support OpenAI-compatible endpoints or additional named workspaces when requirements grow. Separately, **AI Management (Pro)** documents how operators manage workspaces without redeployments once your organization has the module packages on its NuGet feed and an appropriate license.

---

## References

- [ABP Artificial Intelligence overview](https://abp.io/docs/latest/framework/infrastructure/artificial-intelligence/)
- [Microsoft.Extensions.AI usage in ABP Framework](https://abp.io/docs/latest/framework/infrastructure/artificial-intelligence/microsoft-extensions-ai)
- [AI Management (Pro) module](https://abp.io/docs/latest/modules/ai-management)
- [Volo.Abp.AI package detail](https://abp.io/package-detail/Volo.Abp.AI)
- [ABP modularity basics](https://abp.io/docs/latest/framework/architecture/modularity/basics)
- [ABP CLI](https://abp.io/docs/latest/cli)
- [ABP Framework Documentation](https://abp.io/docs/latest/)

---

## Source Code

The complete source code for this article is available on GitHub:
[abp-ai-management](https://github.com/mahmudul01/abp-ai-management)
