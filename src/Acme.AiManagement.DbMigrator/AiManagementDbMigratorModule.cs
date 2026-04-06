using Acme.AiManagement.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace Acme.AiManagement.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(AiManagementEntityFrameworkCoreModule),
    typeof(AiManagementApplicationContractsModule)
)]
public class AiManagementDbMigratorModule : AbpModule
{
}
