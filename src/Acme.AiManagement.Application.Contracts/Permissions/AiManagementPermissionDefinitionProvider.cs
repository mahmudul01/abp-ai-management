using Acme.AiManagement.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace Acme.AiManagement.Permissions;

public class AiManagementPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(AiManagementPermissions.GroupName);

        myGroup.AddPermission(AiManagementPermissions.Dashboard.Host, L("Permission:Dashboard"), MultiTenancySides.Host);
        myGroup.AddPermission(AiManagementPermissions.Dashboard.Tenant, L("Permission:Dashboard"), MultiTenancySides.Tenant);

        var aiAssistant = myGroup.AddPermission(AiManagementPermissions.AiAssistant.Default, L("Permission:AiAssistant"), MultiTenancySides.Both);
        aiAssistant.AddChild(AiManagementPermissions.AiAssistant.Chat, L("Permission:AiAssistant.Chat"));

        //Define your own permissions here. Example:
        //myGroup.AddPermission(AiManagementPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<AiManagementResource>(name);
    }
}
