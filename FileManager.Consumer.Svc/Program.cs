using FileManager.Consumer.Svc;

var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();
builder.AddEventHubOptions();

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
