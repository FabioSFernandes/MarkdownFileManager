using FileManager.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Microsoft.Extensions.Hosting;

public static class EventHubOptionsExtensions
{
    public static IHostApplicationBuilder AddEventHubOptions(
        this IHostApplicationBuilder builder)
    {
        builder.Services
            .AddOptions<EventHubEndpointOptions>()
            .Bind(builder.Configuration.GetSection(EventHubEndpointOptions.SectionName))
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.FullyQualifiedNamespace),
                "EventHub:FullyQualifiedNamespace is required.")
            .ValidateOnStart();

        builder.Services
            .AddOptions<EventHubTopicAuthOptions>()
            .Bind(builder.Configuration.GetSection(EventHubTopicAuthOptions.SectionName))
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.Topic),
                "EventHub:Topic is required.")
            .Validate(
                options => string.IsNullOrWhiteSpace(options.ClientSecret)
                    || (!string.IsNullOrWhiteSpace(options.TenantId)
                        && !string.IsNullOrWhiteSpace(options.ClientId)),
                "EventHub:TenantId and EventHub:ClientId are required when ClientSecret is set.")
            .ValidateOnStart();

        return builder;
    }
}
