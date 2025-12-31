var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.DriveClone>("driveclone");

builder.Build().Run();
