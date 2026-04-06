using Acme.AiManagement.Localization;
using Volo.Abp.Application.Services;

namespace Acme.AiManagement;

/* Inherit your application services from this class.
 */
public abstract class AiManagementAppService : ApplicationService
{
    protected AiManagementAppService()
    {
        LocalizationResource = typeof(AiManagementResource);
    }
}
