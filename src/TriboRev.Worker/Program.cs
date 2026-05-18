using TriboRev.Application;
using TriboRev.Infrastructure;
using TriboRev.Worker;
using TriboRev.Worker.Options;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.Configure<DispatchJobOptions>(
    builder.Configuration.GetSection(DispatchJobOptions.SectionName));

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

builder.Services.AddHostedService<AlertDispatchWorker>();

var host = builder.Build();
await host.RunAsync();
