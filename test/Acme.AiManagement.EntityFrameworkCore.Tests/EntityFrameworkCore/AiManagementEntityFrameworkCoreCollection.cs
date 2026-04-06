using Xunit;

namespace Acme.AiManagement.EntityFrameworkCore;

[CollectionDefinition(AiManagementTestConsts.CollectionDefinitionName)]
public class AiManagementEntityFrameworkCoreCollection : ICollectionFixture<AiManagementEntityFrameworkCoreFixture>
{

}
