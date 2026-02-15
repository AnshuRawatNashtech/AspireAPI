var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres");

var database = postgres.AddDatabase("appdb");

builder.AddProject<Projects.SimpleAPI_ApiService>("apiservice")
       .WithReference(database);

builder.Build().Run();