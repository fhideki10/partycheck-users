# PartyCheck Users API 🎉

API de gestão de usuários do sistema PartyCheck, desenvolvida com .NET 8 e otimizada para AWS Lambda com Native AOT.

## 🚀 Tecnologias

- **.NET 8** com Native AOT (Ahead-of-Time Compilation)
- **AWS Lambda** com Custom Runtime (`provided.al2023`)
- **AWS Cognito** para autenticação
- **MySQL** com Dapper.AOT
- **ASP.NET Core** Web API

## ⚡ Características

- **Cold Start Ultra-rápido:** 50-200ms (vs 1-3s do runtime gerenciado)
- **Baixo Consumo de Memória:** ~80-120 MB
- **Alta Performance:** Compilação nativa para Linux x64
- **Source Generation:** Dapper.AOT e System.Text.Json Source Generators
- **Serverless:** Deploy direto no AWS Lambda

---

## 📋 Pré-requisitos

### Para Desenvolvimento Local:
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- MySQL (ou acesso a uma instância RDS)
- AWS Cognito User Pool configurado

### Para Deploy:
- [AWS CLI](https://aws.amazon.com/cli/) configurado
- [Amazon.Lambda.Tools](https://github.com/aws/aws-extensions-for-dotnet-cli):
  ```bash
  dotnet tool install -g Amazon.Lambda.Tools
  ```

---

## 🛠️ Configuração Local

### 1. Clone o repositório

```bash
git clone <repository-url>
cd partycheck-users
```

### 2. Configure as variáveis de ambiente

Crie o arquivo `src/PartyCheck.Users.Api/appsettings.LOCAL.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=partycheck;User=root;Password=yourpassword;"
  },
  "AWS": {
    "Region": "us-east-1",
    "Cognito": {
      "UserPoolId": "us-east-1_xxxxxxxxx",
      "ClientId": "your-client-id"
    }
  }
}
```

### 3. Execute localmente

```bash
cd src/PartyCheck.Users.Api
dotnet run --environment LOCAL
```

A API estará disponível em: `http://localhost:5000`
Swagger UI: `http://localhost:5000`

---

## 🚀 Deploy para AWS Lambda

### Opção 1: Script Automatizado (Recomendado)

**Windows (PowerShell):**
```powershell
.\deploy-lambda.ps1
```

**Linux/Mac:**
```bash
chmod +x deploy-lambda.sh
./deploy-lambda.sh
```

### Opção 2: Manual

```bash
cd src/PartyCheck.Users.Api
dotnet clean -c Release
dotnet publish -c Release -r linux-x64 --self-contained true
dotnet lambda deploy-function
```

**⏱️ Nota:** A compilação com Native AOT pode levar 3-10 minutos. Isso é normal!

---

## 📁 Estrutura do Projeto

```
partycheck-users/
├── src/
│   └── PartyCheck.Users.Api/
│       ├── Controllers/           # Endpoints da API
│       ├── Services/              # Lógica de negócio
│       ├── Repositories/          # Acesso a dados
│       ├── Models/                # Modelos de domínio
│       ├── Middleware/            # Middlewares customizados
│       ├── Extensions/            # Extension methods
│       └── Program.cs             # Entry point
├── deploy-lambda.ps1              # Script de deploy (Windows)
├── deploy-lambda.sh               # Script de deploy (Linux/Mac)
└── DEPLOY_AOT_INSTRUCTIONS.md     # Documentação detalhada
```

---

## 🔧 Configurações do Lambda

### Arquivo: `aws-lambda-tools-defaults.json`

```json
{
  "function-runtime": "provided.al2023",   // Custom Runtime para AOT
  "function-handler": "bootstrap",          // Executável nativo
  "function-memory-size": 512,             // Memória recomendada
  "function-timeout": 30,
  "function-name": "partycheck-users-api",
  "function-architecture": "x86_64"
}
```

### Variáveis de Ambiente (Lambda)

Configure no AWS Lambda Console ou via CloudFormation/Terraform:

```
ASPNETCORE_ENVIRONMENT=Production
ConnectionStrings__DefaultConnection=<sua-connection-string>
AWS__Cognito__UserPoolId=<user-pool-id>
AWS__Cognito__ClientId=<client-id>
```

---

## 📊 Endpoints Principais

### Health Check
```http
GET /health
```

### Usuários
```http
GET    /api/users              # Listar usuários
GET    /api/users/{id}         # Obter usuário por ID
POST   /api/users              # Criar usuário
PUT    /api/users/{id}         # Atualizar usuário
DELETE /api/users/{id}         # Deletar usuário
```

### Autenticação

Todos os endpoints (exceto `/health`) requerem autenticação via JWT Bearer Token do AWS Cognito:

```http
Authorization: Bearer <cognito-jwt-token>
```

---

## 🐛 Troubleshooting

### Erro: `Runtime.InvalidEntrypoint`

**Causa:** O executável `bootstrap` não foi encontrado.

**Solução:** Certifique-se que `<AssemblyName>bootstrap</AssemblyName>` está no `.csproj`

### Erro: `.deps.json file is missing`

**Causa:** Tentou usar runtime `dotnet8` com Native AOT.

**Solução:** Use runtime `provided.al2023` no `aws-lambda-tools-defaults.json`

### Lambda Timeout

**Causa:** Cold start ou consultas lentas ao banco.

**Solução:**
- Aumente a memória (mais CPU = menos cold start)
- Configure RDS Proxy para pool de conexões
- Otimize queries SQL

Para mais detalhes, consulte: [DEPLOY_AOT_INSTRUCTIONS.md](./DEPLOY_AOT_INSTRUCTIONS.md)

---

## 📈 Performance

### Métricas Esperadas:

| Métrica | Valor |
|---------|-------|
| Cold Start | 50-200ms |
| Warm Invocation | 5-20ms |
| Memória (idle) | ~80 MB |
| Memória (load) | ~120 MB |
| Tamanho Deploy | ~45 MB |

### Comparação: Native AOT vs Managed

| | Native AOT | Managed (.NET 8) |
|---|------------|------------------|
| **Cold Start** | 50-200ms | 1-3 segundos |
| **Memória** | ~80-120 MB | ~150-200 MB |
| **Custo** | 💰 Mais barato | 💰💰 Mais caro |
| **Build Time** | 3-10 minutos | ~30 segundos |
| **Complexidade** | ⚠️ Requer cuidado | ✅ Simples |

---

## 🔐 Segurança

- ✅ Autenticação via AWS Cognito JWT
- ✅ Autorização por role/claims
- ✅ Validação de entrada
- ✅ SQL parametrizado (Dapper)
- ✅ HTTPS obrigatório (API Gateway)
- ✅ Secrets via AWS Systems Manager ou Secrets Manager

---

## 📚 Documentação Adicional

- [DEPLOY_AOT_INSTRUCTIONS.md](./DEPLOY_AOT_INSTRUCTIONS.md) - Guia completo de deploy
- [AWS Lambda Documentation](https://docs.aws.amazon.com/lambda/)
- [.NET Native AOT](https://learn.microsoft.com/dotnet/core/deploying/native-aot/)

---

## 🤝 Contribuindo

1. Faça fork do projeto
2. Crie uma branch para sua feature (`git checkout -b feature/nova-feature`)
3. Commit suas mudanças (`git commit -m 'Add: nova feature'`)
4. Push para a branch (`git push origin feature/nova-feature`)
5. Abra um Pull Request

---

## 📝 Licença

[Adicione sua licença aqui]

---

## 👥 Autores

PartyCheck Team

---

## 🆘 Suporte

Para problemas ou dúvidas:
- Abra uma issue no GitHub
- Consulte a [documentação detalhada](./DEPLOY_AOT_INSTRUCTIONS.md)
- Verifique os logs no CloudWatch

---

**Desenvolvido com ❤️ usando .NET 8 e AWS Lambda**
