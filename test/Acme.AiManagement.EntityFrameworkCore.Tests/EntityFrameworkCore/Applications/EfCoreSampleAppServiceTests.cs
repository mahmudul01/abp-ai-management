using Acme.AiManagement.Samples;
using Xunit;

namespace Acme.AiManagement.EntityFrameworkCore.Applications;

[Collection(AiManagementTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<AiManagementEntityFrameworkCoreTestModule>
{

}
