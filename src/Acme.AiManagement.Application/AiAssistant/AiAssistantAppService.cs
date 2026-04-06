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
