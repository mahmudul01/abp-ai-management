namespace Acme.AiManagement.Permissions;

public static class AiManagementPermissions
{
    public const string GroupName = "AiManagement";

    public static class Dashboard
    {
        public const string DashboardGroup = GroupName + ".Dashboard";
        public const string Host = DashboardGroup + ".Host";
        public const string Tenant = DashboardGroup + ".Tenant";
    }

    public static class AiAssistant
    {
        public const string Default = GroupName + ".AiAssistant";
        public const string Chat = Default + ".Chat";
    }

    //Add your own permission names. Example:
    //public const string MyPermission1 = GroupName + ".MyPermission1";
}
