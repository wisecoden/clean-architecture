# CleanArch PDV — Catálogo & Gestão de Vendas (.NET 8)

Sistema corporativo interno para gestão de catálogo de produtos, categorias e registro de vendas (PDV), desenvolvido com **ASP.NET Core 8 MVC / Razor Pages**, **Entity Framework Core 8**, **ASP.NET Core Identity (RBAC)** e **xUnit**, seguindo os princípios da **Clean Architecture**.

---

## Visão Geral do Produto

A aplicação atende à operação comercial interna de uma loja/empresa com catálogo compartilhado e controle de acesso baseado em perfis (**RBAC**):

- **Administrador (`Admin` / Gerente):**
  - Gerencia o catálogo único da empresa (**Produtos** e **Categorias**);
  - Cadastra novos colaboradores no menu **Equipe** (o auto-cadastro público é bloqueado para impedir acessos externos não autorizados);
  - Acompanha o **Dashboard consolidado** (faturamento total, total de vendas, ticket médio e últimas vendas de toda a equipe);
  - Filtra vendas por período e por vendedor, podendo realizar estornos.
- **Vendedor (`Seller` / Caixa):**
  - Consulta o catálogo compartilhado de produtos e categorias da empresa em modo leitura;
  - Registra novas vendas com filtro instantâneo de catálogo e cálculo prévio de total;
  - Acompanha suas próprias métricas e histórico de vendas realizadas.

---

## Arquitetura em Camadas

```mermaid
flowchart TD
    MVC["CleanArch.MVC (Apresentação: Controllers, Views, Program.cs)"]
    IoC["CleanArch.Infra.IoC (Composição e Injeção de Dependências)"]
    Infra["CleanArch.Infra.Data (EF Core, SQL Server, Identity, Repositórios)"]
    App["CleanArch.Application (Casos de Uso, ViewModels, Mapeamentos Explícitos)"]
    Domain["CleanArch.Domain (Entidades Ricas, Regras, Interfaces, Paginação)"]
    Tests["CleanArch.Domain.Tests (Testes Unitários com xUnit)"]

    MVC --> IoC
    MVC --> App
    IoC --> App
    IoC --> Infra
    IoC --> Domain
    Infra --> App
    Infra --> Domain
    App --> Domain
    Tests --> App
    Tests --> Domain
```

### Destaques Técnicos
- **Domínio Rico (`DomainExceptionValidation`):** invariantes encapsuladas diretamente nas entidades (`Product`, `Category`, `Invoice`, `InvoiceProduct`), com `Invoice` atuando como *Aggregate Root* responsável por consolidar itens e calcular o próprio `Total`.
- **Segurança em Profundidade:** validação de permissões (`Admin` vs `Seller`) nas Views, nos Controllers (`[Authorize(Roles = ...)]` + `[ValidateAntiForgeryToken]`) e na camada de Aplicação, além de cálculo autoritativo de preços no servidor (ignorando valores vindos do HTML) e bloqueio `DeleteBehavior.Restrict` para preservar o histórico de produtos já vendidos.
- **Performance no SQL Server / EF Core:** consultas de listagem e dashboard com `AsNoTracking()`, `AsSplitQuery()`, paginação no banco (`Skip`/`Take`), filtros SARGable de data e índices compostos (`IX_Invoices_UserId_CreatedAt`, `IX_Products_Name` e índice único `IX_Categories_Name`).
- **Zero AutoMapper:** mapeamentos explícitos via métodos de extensão em C# puro (`EntityMappingExtensions`), sem *reflection* em tempo de execução.
- **Testes Automatizados & CI:** suíte **xUnit** (`CleanArch.Domain.Tests`) validando invariantes de domínio e regras de aplicação, executada automaticamente via **GitHub Actions** (`.github/workflows/dotnet-ci.yml`).

---

## Como Executar Localmente

### Pré-requisitos
- **.NET 8 SDK** (ou superior com runtime .NET 8)
- **SQL Server** local

### 1. Configurar String de Conexão
Verifique a string `DefaultConnection` em `CleanArch.MVC/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Initial Catalog=CleanArchDB;Integrated Security=True;Trust Server Certificate=true"
}
```
*(Ajuste `Server` para o nome da sua instância, como `.\SQLEXPRESS` ou `(localdb)\mssqllocaldb`, se necessário.)*

### 2. Executar a Aplicação
Na raiz da solução:

```bash
dotnet run --project CleanArch.MVC --launch-profile http
```

Ao iniciar, o `DatabaseInitializer` **aplica automaticamente as migrations**, cria o catálogo inicial de categorias/produtos e provisiona duas contas de demonstração prontas para teste:

| Perfil | E-mail | Senha |
| :--- | :--- | :--- |
| **Administrador (`Admin`)** | `admin@cleanarch.com` | `Admin@123` |
| **Vendedor (`Seller`)** | `vendedor@cleanarch.com` | `Vendedor@123` |

Acesse no navegador: http://localhost:5098

### 3. Executar os Testes Unitários

```bash
dotnet test CleanArch.sln
```

---

Feito por [Wisecode](https://github.com/wisecoden)
