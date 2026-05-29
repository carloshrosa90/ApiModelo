# API Modelo - Web API com DDD e Dapper

##  Descrição

Este é um projeto de Web API desenvolvido em .NET 8 seguindo os princípios da **Domain-Driven Design (DDD)** e utilizando o **Dapper** como ORM para acesso a dados. O projeto implementa autenticação JWT e documentação automática com Swagger.

## Arquitetura

O projeto está organizado em **4 camadas principais** seguindo o padrão DDD:

##  Camadas da Arquitetura

### 1. **API (Apresentação)**
- **Responsabilidade**: Controllers, configuração da aplicação, middleware
- **Tecnologias**: ASP.NET Core, Swagger, JWT Authentication
- **Arquivos principais**:
  - `Program.cs` - Configuração da aplicação
  - `Controllers/` - Endpoints da API
  - `wwwroot/` - Interface do Swagger

### 2. **Aplicacao (Aplicação)**
- **Responsabilidade**: Casos de uso, serviços de aplicação, DTOs
- **Tecnologias**: Serviços de aplicação, DTOs, interfaces
- **Arquivos principais**:
  - `Servico/` - Implementação dos serviços
  - `DTOs/` - Objetos de transferência de dados
  - `Interfaces/` - Contratos dos serviços

### 3. **Dominio (Domínio)**
- **Responsabilidade**: Entidades, regras de negócio, interfaces dos repositórios
- **Tecnologias**: Entidades do domínio, validações
- **Arquivos principais**:
  - `Entidade/` - Entidades do domínio (Usuario, GrupoMercadoria, etc.)
  - `Interfaces/` - Contratos dos repositórios
  - `Exception/` - Exceções específicas do domínio

### 4. **Infraestrutura (Infraestrutura)**
- **Responsabilidade**: Acesso a dados, implementação dos repositórios
- **Tecnologias**: Dapper, SQL Server
- **Arquivos principais**:
  - `Dados/` - Repositórios e factory de conexão
  - `DbConexaoFactory.cs` - Factory para conexões de banco

## Tecnologias Utilizadas

- **.NET 8** - Framework principal
- **ASP.NET Core** - Web API
- **Dapper** - Micro ORM para acesso a dados
- **SQL Server** - Banco de dados
- **JWT Bearer** - Autenticação
- **Swagger/OpenAPI** - Documentação da API
- **Newtonsoft.Json** - Serialização JSON

## Autenticação

O projeto implementa autenticação JWT com:
- Geração de tokens
- Validação de tokens
- Refresh tokens
- Configuração de segurança por ambiente

## Documentação

A API possui documentação automática via Swagger disponível em:
- **Desenvolvimento**: `http://localhost:porta/swagger`
- **Produção**: Configurado conforme ambiente

## Configuração por Ambiente

O projeto suporta múltiplos ambientes:
- **Desenvolvimento**: `configuracao.Desenvolvimento.json`
- **Homologação**: `configuracao.Homologacao.json`
- **Produção**: `configuracao.Producao.json`

## Dependências Principais

### API
- `Microsoft.AspNetCore.Authentication.JwtBearer`
- `Swashbuckle.AspNetCore`

### Aplicacao
- `System.IdentityModel.Tokens.Jwt`
- `Newtonsoft.Json`
- `Microsoft.Extensions.Configuration`

### Infraestrutura
- `Dapper`
- `Microsoft.Data.SqlClient`

## Princípios DDD Aplicados

1. **Separação de Responsabilidades**: Cada camada tem responsabilidades bem definidas
2. **Inversão de Dependência**: Interfaces no domínio, implementações na infraestrutura
3. **Entidades Ricas**: Entidades com validações e regras de negócio
4. **Repositórios**: Abstração do acesso a dados
5. **Serviços de Aplicação**: Orquestração dos casos de uso

## Fluxo de Dados

```
Controller → Serviço de Aplicação → Repositório → Banco de Dados
     ↓              ↓                    ↓
   DTOs ←      Entidades ←        Dapper/SQL
```

## Próximos Passos

Para executar o projeto:
1. Configurar string de conexão no arquivo de configuração
2. Executar `dotnet restore` para restaurar dependências
3. Executar `dotnet run` na pasta API
4. Acessar a documentação em `/swagger`

ou

1.Abrir Solution no Visual Studio
2.Executar Projeto 

---

**Desenvolvido seguindo os princípios de DDD com foco em manutenibilidade e escalabilidade.** 
