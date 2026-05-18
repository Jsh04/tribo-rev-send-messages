# TriboRev - Disparo de Alertas SMS e WhatsApp (.NET 9)

## Estrutura da solucao

```text
TriboRev.sln
src/
  TriboRev.Domain/
  TriboRev.Application/
  TriboRev.Infrastructure/
    Messaging/
      MessageDispatcher.cs
    Options/
      MessagingProviderOptions.cs
      VonageOptions.cs
      EvolutionApiOptions.cs
    Senders/
      FakeSmsSender.cs
      FakeWhatsAppSender.cs
      ProviderAwareSmsSender.cs
      ProviderAwareWhatsAppSender.cs
      VonageSmsSender.cs
      EvolutionWhatsAppSender.cs
  TriboRev.Worker/
    AlertDispatchWorker.cs
    Program.cs
    appsettings.json
    appsettings.Development.json
```

## Fluxo

1. `AlertDispatchWorker` le configuracao e chama o use case.
2. `DispatchAlertUseCase` percorre os destinatarios e dispara via `IMessageDispatcher`.
3. `MessageDispatcher` envia por canal (`SMS`/`WhatsApp`) usando `ISmsSender` e `IWhatsAppSender`.
4. Infrastructure escolhe provider por canal (`SmsProvider` e `WhatsAppProvider`) com fallback em `Provider`.
5. Falhas por destinatario/canal sao registradas sem interromper o lote.
6. Quando configurado, SMS usa Vonage e WhatsApp usa Evolution API local.

## Configuracao de segredos

Nunca deixe credenciais no repositorio.

Exemplo com User Secrets (projeto Worker):

```powershell
dotnet user-secrets set "Messaging:SmsProvider" "Vonage" --project src/TriboRev.Worker
dotnet user-secrets set "Messaging:WhatsAppProvider" "Evolution" --project src/TriboRev.Worker
dotnet user-secrets set "Messaging:Vonage:ApiKey" "<seu-api-key>" --project src/TriboRev.Worker
dotnet user-secrets set "Messaging:Vonage:ApiSecret" "<seu-api-secret>" --project src/TriboRev.Worker
dotnet user-secrets set "Messaging:Vonage:SmsFrom" "TriboREV" --project src/TriboRev.Worker
dotnet user-secrets set "Messaging:EvolutionApi:BaseUrl" "http://localhost:8080" --project src/TriboRev.Worker
dotnet user-secrets set "Messaging:EvolutionApi:ApiKey" "<seu-api-key-local>" --project src/TriboRev.Worker
dotnet user-secrets set "Messaging:EvolutionApi:Instance" "<nome-da-instancia>" --project src/TriboRev.Worker
```

Exemplo com variaveis de ambiente:

```powershell
$env:Messaging__SmsProvider="Vonage"
$env:Messaging__WhatsAppProvider="Evolution"
$env:Messaging__Vonage__ApiKey="<seu-api-key>"
$env:Messaging__Vonage__ApiSecret="<seu-api-secret>"
$env:Messaging__Vonage__SmsFrom="TriboREV"
$env:Messaging__EvolutionApi__BaseUrl="http://localhost:8080"
$env:Messaging__EvolutionApi__ApiKey="<seu-api-key-local>"
$env:Messaging__EvolutionApi__Instance="<nome-da-instancia>"
```

## Execucao

```powershell
dotnet build TriboRev.sln
dotnet run --project src/TriboRev.Worker
```
