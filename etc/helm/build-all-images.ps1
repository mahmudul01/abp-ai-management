./build-image.ps1 -ProjectPath "../../src/Acme.AiManagement.DbMigrator/Acme.AiManagement.DbMigrator.csproj" -ImageName aimanagement/dbmigrator
./build-image.ps1 -ProjectPath "../../src/Acme.AiManagement.HttpApi.Host/Acme.AiManagement.HttpApi.Host.csproj" -ImageName aimanagement/httpapihost
./build-image.ps1 -ProjectPath "../../angular" -ImageName aimanagement/angular -ProjectType "angular"
