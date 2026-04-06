using Volo.Abp.Settings;

namespace Acme.AiManagement.Settings;

public class AiManagementSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(AiManagementSettings.MySetting1));
    }
}
