using Volo.Abp.Modularity;

namespace Acme.AiManagement;

[DependsOn(
    typeof(AiManagementApplicationModule),
    typeof(AiManagementDomainTestModule)
)]
public class AiManagementApplicationTestModule : AbpModule
{

}
