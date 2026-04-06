using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace Acme.AiManagement.Data;

/* This is used if database provider does't define
 * IAiManagementDbSchemaMigrator implementation.
 */
public class NullAiManagementDbSchemaMigrator : IAiManagementDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
