using Volo.Abp.Modularity;

namespace Acme.AiManagement;

[DependsOn(
    typeof(AiManagementDomainModule),
    typeof(AiManagementTestBaseModule)
)]
public class AiManagementDomainTestModule : AbpModule
{

}
