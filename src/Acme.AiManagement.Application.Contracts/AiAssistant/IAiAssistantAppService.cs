using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Acme.AiManagement.AiAssistant;

public interface IAiAssistantAppService : IApplicationService
{
    Task<AiChatResponseDto> ChatAsync(AiChatRequestDto input);
}
