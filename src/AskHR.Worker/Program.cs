using AskHR.Infrastructure.Extensions;
using AskHR.Worker.Workers;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddAskHRInfrastructure(builder.Configuration);
builder.Services.AddHostedService<SharePointSyncWorker>();

var host = builder.Build();
host.Run();