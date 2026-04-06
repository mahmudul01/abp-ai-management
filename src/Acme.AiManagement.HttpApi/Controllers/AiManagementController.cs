using Acme.AiManagement.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace Acme.AiManagement.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class AiManagementController : AbpControllerBase
{
    protected AiManagementController()
    {
        LocalizationResource = typeof(AiManagementResource);
    }
}
