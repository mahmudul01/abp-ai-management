using Microsoft.Extensions.Localization;
using Acme.AiManagement.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace Acme.AiManagement;

[Dependency(ReplaceServices = true)]
public class AiManagementBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<AiManagementResource> _localizer;

    public AiManagementBrandingProvider(IStringLocalizer<AiManagementResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
