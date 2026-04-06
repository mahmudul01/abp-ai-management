using Volo.Abp.Modularity;

namespace Acme.AiManagement;

public abstract class AiManagementApplicationTestBase<TStartupModule> : AiManagementTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
