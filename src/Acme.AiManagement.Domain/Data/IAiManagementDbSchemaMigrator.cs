using System.Threading.Tasks;

namespace Acme.AiManagement.Data;

public interface IAiManagementDbSchemaMigrator
{
    Task MigrateAsync();
}
