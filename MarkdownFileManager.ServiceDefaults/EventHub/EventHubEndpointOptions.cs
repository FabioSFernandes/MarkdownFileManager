namespace FileManager.Configuration;

/// <summary>
/// Configuração genérica de conexão com o Azure Event Hub.
/// </summary>
public sealed class EventHubEndpointOptions
{
    public const string SectionName = "EventHub";

    /// <summary>
    /// Namespace FQDN, ex.: meu-namespace.servicebus.windows.net
    /// </summary>
    public string FullyQualifiedNamespace { get; set; } = string.Empty;

    /// <summary>
    /// Consumer group usado pelo subscriber. Padrão: $Default
    /// </summary>
    public string ConsumerGroup { get; set; } = "$Default";
}
