using Azure.Core;
using Azure.Identity;

namespace FileManager.Configuration;

public static class AzureCredentialFactory
{
    /// <summary>
    /// Usa ClientSecret quando configurado (dev/staging).
    /// Com chaves vazias, usa DefaultAzureCredential (Managed Identity em produção).
    /// </summary>
    public static TokenCredential Create(EventHubTopicAuthOptions auth)
    {
        if (!string.IsNullOrWhiteSpace(auth.ClientSecret))
        {
            return new ClientSecretCredential(
                auth.TenantId,
                auth.ClientId,
                auth.ClientSecret);
        }

        return new DefaultAzureCredential();
    }
}
