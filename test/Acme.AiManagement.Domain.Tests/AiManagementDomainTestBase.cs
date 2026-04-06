using Volo.Abp.Modularity;

namespace Acme.AiManagement;

/* Inherit from this class for your domain layer tests. */
public abstract class AiManagementDomainTestBase<TStartupModule> : AiManagementTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
