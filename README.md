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
      TwilioOptions.cs
      VonageOptions.cs
    Senders/
      FakeSmsSender.cs
      FakeWhatsAppSender.cs
      ProviderAwareSmsSender.cs
      ProviderAwareWhatsAppSender.cs
      TwilioSmsSender.cs
      VonageSmsSender.cs
      VonageWhatsAppSender.cs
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
6. Quando configurado, SMS usa Twilio e WhatsApp usa Vonage.

## Configuracao de segredos

Nunca deixe credenciais no repositorio.

Exemplo com User Secrets (projeto Worker):

```powershell
dotnet user-secrets set "Messaging:SmsProvider" "Twilio" --project src/TriboRev.Worker
dotnet user-secrets set "Messaging:WhatsAppProvider" "Vonage" --project src/TriboRev.Worker
dotnet user-secrets set "Messaging:Twilio:AccountSid" "<seu-account-sid>" --project src/TriboRev.Worker
dotnet user-secrets set "Messaging:Twilio:AuthToken" "<seu-auth-token>" --project src/TriboRev.Worker
dotnet user-secrets set "Messaging:Twilio:SmsFrom" "+15551234567" --project src/TriboRev.Worker
dotnet user-secrets set "Messaging:Vonage:BaseUrl" "https://rest.nexmo.com" --project src/TriboRev.Worker
dotnet user-secrets set "Messaging:Vonage:WhatsAppBaseUrl" "https://messages-sandbox.nexmo.com" --project src/TriboRev.Worker
dotnet user-secrets set "Messaging:Vonage:ApiKey" "<seu-api-key>" --project src/TriboRev.Worker
dotnet user-secrets set "Messaging:Vonage:ApiSecret" "<seu-api-secret>" --project src/TriboRev.Worker
dotnet user-secrets set "Messaging:Vonage:WhatsAppFrom" "14157386102" --project src/TriboRev.Worker
```

Exemplo com variaveis de ambiente:

```powershell
$env:Messaging__SmsProvider="Twilio"
$env:Messaging__WhatsAppProvider="Vonage"
$env:Messaging__Twilio__AccountSid="<seu-account-sid>"
$env:Messaging__Twilio__AuthToken="<seu-auth-token>"
$env:Messaging__Twilio__SmsFrom="+15551234567"
$env:Messaging__Vonage__BaseUrl="https://rest.nexmo.com"
$env:Messaging__Vonage__WhatsAppBaseUrl="https://messages-sandbox.nexmo.com"
$env:Messaging__Vonage__ApiKey="<seu-api-key>"
$env:Messaging__Vonage__ApiSecret="<seu-api-secret>"
$env:Messaging__Vonage__WhatsAppFrom="14157386102"
```

## Execucao

```powershell
dotnet build TriboRev.sln
dotnet run --project src/TriboRev.Worker
```
