using Acme.AiManagement.Samples;
using Xunit;

namespace Acme.AiManagement.EntityFrameworkCore.Domains;

[Collection(AiManagementTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<AiManagementEntityFrameworkCoreTestModule>
{

}
