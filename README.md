# FileManager com .NET Aspire + Event Hub

Solução de treinamento para publicar e processar notificações de arquivos em
um Azure Event Hub.

Autenticação via `AzureCredentialFactory`: com `ClientSecret` preenchido usa
client credentials (dev/staging); com chaves vazias usa `DefaultAzureCredential`
(Managed Identity em produção).

## Projetos

- `FileManager.Publisher.Api`: publisher. Expõe `POST /api/file-notifications`.
- `FileManager.Consumer.Svc`: subscriber. Lê eventos do Event Hub.
- `MarkdownFileManager.AppHost`: orquestra os projetos localmente com .NET Aspire.
- `MarkdownFileManager.ServiceDefaults`: health checks, service discovery,
  resiliência HTTP, OpenTelemetry e Options do Event Hub.

## Configuração (Options)

```json
{
  "EventHub": {
    "FullyQualifiedNamespace": "meu-namespace.servicebus.windows.net",
    "ConsumerGroup": "$Default",
    "Topic": "file-notifications",
    "TenantId": "<tenant-id>",
    "ClientId": "<app-client-id>",
    "ClientSecret": "<app-client-secret>"
  }
}
```

- `EventHubEndpointOptions`: conexão genérica (`FullyQualifiedNamespace`, `ConsumerGroup`)
- `EventHubTopicAuthOptions`: tópico + credenciais (`Topic`, `TenantId`, `ClientId`, `ClientSecret`)

## Aspire AppHost

Configure os parâmetros no User Secrets do AppHost:

```powershell
dotnet user-secrets set "Parameters:eventhub-namespace" "meu-namespace.servicebus.windows.net" --project .\MarkdownFileManager.AppHost\MarkdownFileManager.AppHost.csproj
dotnet user-secrets set "Parameters:eventhub-topic" "file-notifications" --project .\MarkdownFileManager.AppHost\MarkdownFileManager.AppHost.csproj
dotnet user-secrets set "Parameters:eventhub-tenant-id" "<tenant-id>" --project .\MarkdownFileManager.AppHost\MarkdownFileManager.AppHost.csproj
dotnet user-secrets set "Parameters:eventhub-client-id" "<client-id>" --project .\MarkdownFileManager.AppHost\MarkdownFileManager.AppHost.csproj
dotnet user-secrets set "Parameters:eventhub-client-secret" "<client-secret>" --project .\MarkdownFileManager.AppHost\MarkdownFileManager.AppHost.csproj
```

O AppHost injeta essas variáveis como `EventHub__*` nos dois projetos.

Para executar API ou subscriber diretamente, configure a seção `EventHub` nos
User Secrets de cada projeto.

## Executar com Aspire

```powershell
dotnet run --project .\MarkdownFileManager.AppHost\MarkdownFileManager.AppHost.csproj
```

## Publish / produção

O **AppHost não é publicado como serviço de produção**. Ele é o orquestrador
de desenvolvimento. Em produção você publica:

- `FileManager.Publisher.Api`
- `FileManager.Consumer.Svc`

Configure `EventHub:FullyQualifiedNamespace` e `EventHub:Topic` em cada um.
Deixe `TenantId` / `ClientId` / `ClientSecret` vazios para Managed Identity
(e conceda RBAC Sender/Receiver à identity do recurso).

## Testar

Abra `MarkdownFileManager.http` no VS Code ou Cursor e execute uma requisição.
O subscriber registrará o arquivo processado no console.
