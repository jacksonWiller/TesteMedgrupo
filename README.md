# Teste Tecnico - Desenvolvedor .NET Core

## Sobre o desafio

Este projeto representa um teste tecnico de BackEnd com foco em C# e .NET, voltado para construcao de uma API REST de gerenciamento de contatos.

O objetivo principal e avaliar:

- Modelagem de dominio e regras de negocio
- Organizacao de arquitetura em camadas
- Qualidade de codigo (SOLID, baixo acoplamento, reutilizacao)
- Persistencia em SQL Server
- Cobertura com testes automatizados

## Escopo funcional do teste

A API deve permitir:

- Criar contato
- Listar contatos
- Visualizar detalhes de um contato
- Atualizar contato
- Desativar contato
- Excluir contato

Campos esperados no cadastro:

- Nome
- Data de nascimento
- Sexo
- Idade (calculada em tempo de execucao)

Regras de negocio importantes:

- Contato deve ser maior de idade
- Idade nao pode ser 0
- Data de nascimento nao pode ser maior que a data atual
- Listagem e visualizacao devem considerar somente contatos ativos

## Estrutura da solucao

- `Back/Contatos.Api`: camada de API (controllers, configuracoes, Swagger)
- `Back/Contatos.Aplicacao`: casos de uso (commands e queries)
- `Back/Contatos.Dominio`: entidades, contratos e regras de dominio
- `Back/Contatos.Infra`: acesso a dados, contexto EF Core e repositorios
- `Back/Contatos.Teste`: testes automatizados

## Como executar

### 1. Pre-requisitos

- .NET SDK 8 ou superior
- SQL Server em execucao
- (Opcional) dotnet-ef para comandos de migration

### 2. Configurar conexao com banco

No arquivo `Back/Contatos.Api/appsettings.json`, ajuste a connection string conforme seu ambiente:

```json
"ConnectionStrings": {
  "SqlServer": "Data Source=localhost;Initial Catalog=contato;User ID=sa;Password=YourStrong!Passw0rd;Trust Server Certificate=True;"
}
```

### 3. Restaurar pacotes e compilar

No terminal, a partir da pasta `Back`:

```bash
dotnet restore
dotnet build
```

### 4. Aplicar migrations (se necessario)

Se o banco estiver vazio, execute:

```bash
dotnet ef database update --project .\Contatos.Infra\Contatos.Infra.csproj --startup-project .\Contatos.Api\Contatos.Api.csproj
```

Se nao tiver o EF CLI instalado:

```bash
dotnet tool install --global dotnet-ef
```

### 5. Executar a API

Ainda na pasta `Back`, rode:

```bash
dotnet run --project .\Contatos.Api\Contatos.Api.csproj
```

Swagger (ambiente de desenvolvimento):

- http://localhost:5103/swagger

### 6. Rodar testes automatizados

Na pasta `Back`:

```bash
dotnet test
```