using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var eventHubNamespace = builder.AddParameter("eventhub-namespace");
var eventHubTopic = builder.AddParameter("eventhub-topic");
var eventHubTenantId = builder.AddParameter("eventhub-tenant-id");
var eventHubClientId = builder.AddParameter("eventhub-client-id");
var eventHubClientSecret = builder.AddParameter("eventhub-client-secret", secret: true);

void ConfigureEventHub(IResourceBuilder<ProjectResource> project)
{
    project
        .WithEnvironment("EventHub__FullyQualifiedNamespace", eventHubNamespace)
        .WithEnvironment("EventHub__Topic", eventHubTopic)
        .WithEnvironment("EventHub__TenantId", eventHubTenantId)
        .WithEnvironment("EventHub__ClientId", eventHubClientId)
        .WithEnvironment("EventHub__ClientSecret", eventHubClientSecret);
}

var api = builder.AddProject<Projects.FileManager_Publisher_Api>("api");
ConfigureEventHub(api);

var consumer = builder.AddProject<Projects.FileManager_Consumer_Svc>("notifications");
ConfigureEventHub(consumer);

builder.Build().Run();
