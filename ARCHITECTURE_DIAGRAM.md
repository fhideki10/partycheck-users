# 🏗️ Arquitetura do Deploy - AWS Lambda com Native AOT

## 📐 Diagrama de Fluxo

```
┌─────────────────────────────────────────────────────────────────┐
│                      DESENVOLVIMENTO LOCAL                       │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│  💻 Código C# (.NET 8)                                          │
│  ├─── Controllers/                                              │
│  ├─── Services/                                                 │
│  ├─── Repositories/                                             │
│  └─── Program.cs                                                │
│                                                                  │
│  🔧 Configuração:                                               │
│  ├─── PartyCheck.Users.Api.csproj                              │
│  │     └─── <PublishAot>true</PublishAot>                      │
│  │     └─── <AssemblyName>bootstrap</AssemblyName> ⭐          │
│  │                                                               │
│  └─── aws-lambda-tools-defaults.json                           │
│        └─── "function-runtime": "provided.al2023" ⭐            │
│        └─── "function-handler": "bootstrap" ⭐                  │
│                                                                  │
└────────────────────────┬────────────────────────────────────────┘
                         │
                         │ dotnet publish -c Release -r linux-x64
                         │ --self-contained true
                         ▼
┌─────────────────────────────────────────────────────────────────┐
│                      COMPILAÇÃO (AOT)                            │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│  🔨 Native AOT Compiler                                         │
│  ├─── Analisa código C#                                        │
│  ├─── Gera código nativo (x64)                                 │
│  ├─── Remove código não usado (Tree Shaking)                   │
│  └─── Otimiza para performance                                  │
│                                                                  │
│  ⏱️ Tempo: 3-10 minutos (normal!)                              │
│                                                                  │
│  📦 Saída:                                                      │
│  └─── bin/Release/net8.0/linux-x64/publish/                    │
│        └─── bootstrap (executável nativo) ⭐                    │
│        └─── [libs nativas]                                      │
│                                                                  │
│  ❌ NÃO gera:                                                   │
│  ├─── *.dll                                                     │
│  ├─── *.deps.json                                              │
│  └─── *.runtimeconfig.json                                     │
│                                                                  │
└────────────────────────┬────────────────────────────────────────┘
                         │
                         │ dotnet lambda deploy-function
                         │
                         ▼
┌─────────────────────────────────────────────────────────────────┐
│                      DEPLOY (ZIP)                                │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│  📦 Cria arquivo ZIP (~45 MB)                                   │
│  ├─── bootstrap (executável)                                    │
│  └─── [dependências nativas]                                    │
│                                                                  │
│  ⬆️ Upload para AWS Lambda                                      │
│  └─── us-east-1                                                 │
│                                                                  │
└────────────────────────┬────────────────────────────────────────┘
                         │
                         │
                         ▼
┌─────────────────────────────────────────────────────────────────┐
│                      AWS LAMBDA                                  │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│  ⚙️ Configuração:                                               │
│  ├─── Function Name: partycheck-users-api                      │
│  ├─── Runtime: provided.al2023 (Amazon Linux 2023)             │
│  ├─── Handler: bootstrap ⭐                                     │
│  ├─── Architecture: x86_64                                      │
│  ├─── Memory: 512 MB                                            │
│  └─── Timeout: 30s                                              │
│                                                                  │
│  📂 Estrutura no Lambda (/var/task/):                           │
│  ├─── bootstrap (executável nativo)                            │
│  └─── [libs nativas]                                            │
│                                                                  │
│  🚀 Execução:                                                    │
│  1. Lambda descompacta ZIP                                      │
│  2. Procura executável 'bootstrap' ⭐                           │
│  3. Executa: ./bootstrap                                        │
│  4. ASP.NET Core inicia                                         │
│  5. Processa requisição                                         │
│  6. Retorna resposta                                            │
│                                                                  │
└────────────────────────┬────────────────────────────────────────┘
                         │
                         │
                         ▼
┌─────────────────────────────────────────────────────────────────┐
│                      INVOCAÇÃO                                   │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│  📥 Request (API Gateway / Function URL)                        │
│  │                                                               │
│  ├──► ⚡ Cold Start (primeira vez): ~100-200ms                  │
│  │    ├─── Download do código                                   │
│  │    ├─── Inicialização do container                           │
│  │    ├─── Execução do bootstrap                                │
│  │    └─── Inicialização do ASP.NET                             │
│  │                                                               │
│  └──► 🔥 Warm Start (subsequentes): ~5-20ms                    │
│       └─── Container já está pronto                             │
│                                                                  │
│  📤 Response                                                     │
│  └─── JSON via API Gateway                                      │
│                                                                  │
└─────────────────────────────────────────────────────────────────┘
```

---

## 🔄 Comparação: Managed vs Native AOT

### Runtime Managed (.NET 8)

```
┌──────────────────────────┐
│  dotnet8 runtime         │
├──────────────────────────┤
│                          │
│  Procura por:            │
│  ├─── PartyCheck...dll   │
│  ├─── *.deps.json ⭐     │
│  └─── *.runtimeconfig    │
│                          │
│  Execução:               │
│  └─── JIT Compilation    │
│       (tempo real)       │
│                          │
│  Cold Start: ~1-3s       │
│  Memória: ~200 MB        │
│                          │
└──────────────────────────┘
```

### Native AOT (provided.al2023)

```
┌──────────────────────────┐
│  provided.al2023         │
├──────────────────────────┤
│                          │
│  Procura por:            │
│  └─── bootstrap ⭐       │
│       (executável)       │
│                          │
│  Execução:               │
│  └─── Código Nativo      │
│       (pré-compilado)    │
│                          │
│  Cold Start: ~50-200ms   │
│  Memória: ~100 MB        │
│                          │
└──────────────────────────┘
```

---

## 🔑 Pontos-Chave

### Por que "bootstrap"?

O Lambda Custom Runtime (`provided.al2023`) segue a convenção do AWS Lambda Runtime API:

1. Lambda extrai o ZIP para `/var/task/`
2. Lambda procura por um executável chamado `bootstrap`
3. Lambda executa: `cd /var/task && ./bootstrap`

**Se o nome for diferente → Runtime.InvalidEntrypoint ❌**

### Como garantir o nome correto?

No `.csproj`:
```xml
<AssemblyName>bootstrap</AssemblyName>
```

Isso faz com que o compilador gere:
- ✅ `bootstrap` (correto)
- ❌ `PartyCheck.Users.Api` (errado)

---

## 📊 Fluxo de Requisição Completo

```
Cliente                API Gateway              Lambda                    RDS/MySQL
  │                         │                       │                         │
  │  1. GET /api/users      │                       │                         │
  ├────────────────────────►│                       │                         │
  │                         │  2. Invoke Function   │                         │
  │                         ├──────────────────────►│                         │
  │                         │                       │  3. Cold Start          │
  │                         │                       │  (se necessário)        │
  │                         │                       │  - Executa bootstrap    │
  │                         │                       │  - Inicia ASP.NET       │
  │                         │                       │                         │
  │                         │                       │  4. Query Database      │
  │                         │                       ├────────────────────────►│
  │                         │                       │                         │
  │                         │                       │  5. Retorna Dados       │
  │                         │                       │◄────────────────────────┤
  │                         │                       │                         │
  │                         │  6. Response JSON     │                         │
  │                         │◄──────────────────────┤                         │
  │  7. Response            │                       │                         │
  │◄────────────────────────┤                       │                         │
  │                         │                       │                         │
```

### Autenticação (Cognito)

```
Cliente                API Gateway              Lambda                 Cognito
  │                         │                       │                      │
  │  1. Login               │                       │                      │
  ├────────────────────────────────────────────────────────────────────►│
  │                         │                       │                      │
  │  2. JWT Token           │                       │                      │
  │◄─────────────────────────────────────────────────────────────────────┤
  │                         │                       │                      │
  │  3. GET /api/users      │                       │                      │
  │  + Authorization: Bearer JWT                    │                      │
  ├────────────────────────►│                       │                      │
  │                         │  4. Validate JWT      │                      │
  │                         ├──────────────────────►│                      │
  │                         │                       │  5. Verify Token     │
  │                         │                       ├─────────────────────►│
  │                         │                       │                      │
  │                         │                       │  6. Token Valid      │
  │                         │                       │◄─────────────────────┤
  │                         │                       │                      │
  │                         │  7. Process Request   │                      │
  │                         │◄──────────────────────┤                      │
  │  8. Response            │                       │                      │
  │◄────────────────────────┤                       │                      │
```

---

## 🎯 Checklist de Verificação

Antes do deploy, confirme:

```
✅ Configuração do Projeto (.csproj)
   ├─── ✅ <PublishAot>true</PublishAot>
   ├─── ✅ <AssemblyName>bootstrap</AssemblyName>
   └─── ✅ <SelfContained>true</SelfContained>

✅ Configuração AWS (aws-lambda-tools-defaults.json)
   ├─── ✅ "function-runtime": "provided.al2023"
   ├─── ✅ "function-handler": "bootstrap"
   └─── ✅ "msbuild-parameters": "--self-contained true"

✅ Compilação
   ├─── ✅ dotnet publish -c Release -r linux-x64 --self-contained true
   └─── ✅ Arquivo 'bootstrap' gerado (sem extensão)

✅ Deploy
   ├─── ✅ AWS CLI configurado
   ├─── ✅ Amazon.Lambda.Tools instalado
   └─── ✅ dotnet lambda deploy-function executado com sucesso

✅ Verificação
   ├─── ✅ Função aparece no Console AWS
   ├─── ✅ Runtime: provided.al2023
   ├─── ✅ Handler: bootstrap
   └─── ✅ Teste de invocação funciona
```

---

## 📈 Métricas de Performance

### Cold Start (primeira invocação)
```
Managed Runtime (dotnet8):
├─── Download runtime: ~200ms
├─── JIT Compilation: ~500-1000ms
├─── App initialization: ~500ms
└─── Total: ~1-3 segundos

Native AOT (provided.al2023):
├─── Inicialização: ~50ms
├─── App initialization: ~100ms
└─── Total: ~150-200ms

🎉 Native AOT é ~10x mais rápido!
```

### Warm Start (invocações subsequentes)
```
Managed Runtime (dotnet8): ~10-50ms
Native AOT (provided.al2023): ~5-20ms

🎉 Native AOT é ~2x mais rápido!
```

### Uso de Memória
```
Managed Runtime (dotnet8): ~150-200 MB
Native AOT (provided.al2023): ~80-120 MB

🎉 Native AOT usa ~40% menos memória!
```

---

**🎯 Conclusão:** Native AOT com `provided.al2023` é significativamente mais eficiente para AWS Lambda, mas requer configuração correta do nome do executável (`bootstrap`).
