namespace FileManager.Configuration;

/// <summary>
/// Configuração do tópico (Event Hub) e credenciais opcionais (client credentials).
/// Com ClientSecret vazio, a autenticação usa DefaultAzureCredential (Managed Identity).
/// </summary>
public sealed class EventHubTopicAuthOptions
{
    public const string SectionName = "EventHub";

    /// <summary>
    /// Nome do Event Hub (tópico) para publicar/consumir.
    /// </summary>
    public string Topic { get; set; } = string.Empty;

    /// <summary>
    /// Tenant (diretório) do Microsoft Entra ID. Usado apenas com ClientSecret.
    /// </summary>
    public string TenantId { get; set; } = string.Empty;

    /// <summary>
    /// Application (client) ID do app registration. Usado apenas com ClientSecret.
    /// </summary>
    public string ClientId { get; set; } = string.Empty;

    /// <summary>
    /// Client secret do app registration. Vazio em produção → Managed Identity.
    /// </summary>
    public string ClientSecret { get; set; } = string.Empty;
}
