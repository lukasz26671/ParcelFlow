var builder = DistributedApplication.CreateBuilder(args);

var sql = builder.AddSqlServer("sql")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);

var parcelFlowDb = sql.AddDatabase("ParcelFlow");

builder.AddDotnetProject("api", "../ParcelFlow.Api/ParcelFlow.Api.csproj")
    .WithReference(parcelFlowDb)
    .WaitFor(parcelFlowDb);

builder.Build().Run();
