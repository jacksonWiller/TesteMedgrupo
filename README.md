# Teste Tecnico - Desenvolvedor .NET Core

## 📋 Sobre o Projeto

Este projeto representa um teste tecnico de BackEnd com foco em C# e .NET, voltado para a construcao de uma API REST de gerenciamento de contatos. A solucao foi desenvolvida utilizando **Domain-Driven Design (DDD)** e **Arquitetura Limpa**, seguindo as melhores praticas de desenvolvimento de software.

## 🏗️ Arquitetura e Metodologias

### Domain-Driven Design (DDD)

O projeto adota os principios do DDD para modelar o dominio de negocio de forma clara e organizada:

- **Entidades**: Objetos com identidade propria (ex: `Contato`)
- **Objetos de Valor**: Objetos sem identidade, definidos por seus atributos
- **Regras de Negocio**: Implementadas diretamente nas entidades e objetos de valor
- **Repository Pattern**: Abstracao do acesso a dados, desacoplando o dominio da infraestrutura

### Arquitetura Limpa (Clean Architecture)

A aplicacao segue os principios da Arquitetura Limpa de Robert C. Martin (Uncle Bob), organizando o codigo em camadas concentricas:

```
┌─────────────────────────────────────────┐
│         Presentation Layer              │  ← Contatos.Api (Controllers, Middleware)
├─────────────────────────────────────────┤
│         Application Layer               │  ← Contatos.Aplicacao (Commands, Queries)
├─────────────────────────────────────────┤
│         Domain Layer                    │  ← Contatos.Dominio (Entidades, Regras)
├─────────────────────────────────────────┤
│       Infrastructure Layer              │  ← Contatos.Infra (EF Core, Repositorios)
└─────────────────────────────────────────┘
```

**Principios aplicados:**

- **SOLID**: Principios de design orientado a objetos
- **Baixo Acoplamento**: Camadas internas nao dependem das externas
- **Alta Coesao**: Responsabilidades bem definidas em cada camada
- **Injecao de Dependencia**: Controle de dependencias invertido
- **Testabilidade**: Facilita a criacao de testes automatizados

## 📸 Swagger UI

A API possui documentacao automatica via Swagger, facilitando testes e integracao:

![Swagger UI](https://github.com/jacksonWiller/teste-tecnico-sql-ddd-clean-architecture.net8/blob/main/doc/api-image.png)

## 🎯 Escopo Funcional

A API permite as seguintes operacoes:

- ✅ Criar contato
- ✅ Listar contatos (ativos)
- ✅ Visualizar detalhes de um contato
- ✅ Atualizar contato
- ✅ Desativar contato (soft delete)
- ✅ Excluir contato (hard delete)

### Campos do Contato

| Campo | Tipo | Obrigatorio | Descricao |
|-------|------|-------------|-----------|
| Nome | string | Sim | Nome completo do contato |
| Data de Nascimento | DateTime | Sim | Data de nascimento |
| Sexo | string | Sim | Masculino ou Feminino |
| Idade | int | Calculado | Calculada em tempo de execucao |

### Regras de Negocio

- ⚠️ Contato deve ser maior de idade (18+)
- ⚠️ Idade nao pode ser 0
- ⚠️ Data de nascimento nao pode ser maior que a data atual
- ⚠️ Listagem e visualizacao consideram somente contatos ativos

## � Endpoints da API

A API segue os padroes REST e utiliza HTTP verbs de forma adequada. Todos os endpoints retornam respostas no formato JSON.

### Base URL
```
http://localhost:5103/api/contatos
```

### 1. Criar Contato (Create)

**POST** `/api/contatos`

Cadastra um novo contato na base de dados.

**Request Body:**
```json
{
  "nome": "Joao da Silva",
  "dataNascimento": "1990-05-15",
  "sexo": "Masculino"
}
```

**Respostas:**
- `200 OK` - Contato criado com sucesso
- `400 Bad Request` - Validacao falhou (ex: contato menor de idade)
- `500 Internal Server Error` - Erro interno no servidor

---

### 2. Listar Contatos (Read All)

**GET** `/api/contatos`

Retorna lista de todos os contatos **ativos**.

**Request:**
```http
GET /api/contatos HTTP/1.1
```

**Respostas:**
- `200 OK` - Lista de contatos retornada
- `500 Internal Server Error` - Erro interno no servidor

**Exemplo de Resposta:**
```json
[
  {
    "id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
    "nome": "Joao da Silva",
    "dataNascimento": "1990-05-15",
    "sexo": "Masculino",
    "idade": 33,
    "ativo": true
  }
]
```

---

### 3. Buscar Contato por ID (Read One)

**GET** `/api/contatos/{id}`

Retorna detalhes de um contato especifico pelo seu ID.

**Request:**
```http
GET /api/contatos/a1b2c3d4-e5f6-7890-abcd-ef1234567890 HTTP/1.1
```

**Respostas:**
- `200 OK` - Contato encontrado
- `404 Not Found` - Contato nao encontrado ou inativo
- `500 Internal Server Error` - Erro interno no servidor

---

### 4. Atualizar Contato (Update)

**PUT** `/api/contatos`

Atualiza as informacoes de um contato existente (apenas contatos ativos).

**Request Body:**
```json
{
  "id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "nome": "Joao Silva",
  "dataNascimento": "1990-05-15",
  "sexo": "Masculino"
}
```

**Respostas:**
- `200 OK` - Contato atualizado com sucesso
- `400 Bad Request` - Validacao falhou
- `404 Not Found` - Contato nao encontrado ou inativo
- `500 Internal Server Error` - Erro interno no servidor

---

### 5. Desativar Contato (Soft Delete)

**PATCH** `/api/contatos/{id}/desativar`

Desativa um contato pelo ID (soft delete - marca como inativo).

**Request:**
```http
PATCH /api/contatos/a1b2c3d4-e5f6-7890-abcd-ef1234567890/desativar HTTP/1.1
```

**Respostas:**
- `200 OK` - Contato desativado com sucesso
- `400 Bad Request` - ID invalido
- `404 Not Found` - Contato nao encontrado
- `500 Internal Server Error` - Erro interno no servidor

---

### 6. Excluir Contato (Hard Delete)

**DELETE** `/api/contatos/{id}`

Exclui permanentemente um contato da base de dados.

**Request:**
```http
DELETE /api/contatos/a1b2c3d4-e5f6-7890-abcd-ef1234567890 HTTP/1.1
```

**Respostas:**
- `200 OK` - Contato excluido com sucesso
- `400 Bad Request` - ID invalido
- `404 Not Found` - Contato nao encontrado
- `500 Internal Server Error` - Erro interno no servidor

---

### Resumo dos Endpoints

| Metodo | Endpoint | Descricao | Camada DDD |
|--------|----------|-----------|------------|
| POST | `/api/contatos` | Criar contato | Command |
| GET | `/api/contatos` | Listar contatos | Query |
| GET | `/api/contatos/{id}` | Buscar por ID | Query |
| PUT | `/api/contatos` | Atualizar contato | Command |
| PATCH | `/api/contatos/{id}/desativar` | Desativar contato | Command |
| DELETE | `/api/contatos/{id}` | Excluir contato | Command |

```
Back/
├── Contatos.Api/              # Camada de Presentation (API REST)
│   ├── Controllers/           # Controladores HTTP
│   ├── Extensions/            # Extensions e utilitarios
│   ├── Models/                # Modelos de resposta da API
│   └── Program.cs             # Ponto de entrada
│
├── Contatos.Aplicacao/        # Camada de Application (Casos de Uso)
│   ├── Commands/              # Operacoes de escrita (CUD)
│   │   ├── CreateContato/
│   │   ├── UpdateContato/
│   │   ├── DeleteContato/
│   │   └── DesativarContato/
│   └── Queries/               # Operacoes de leitura (R)
│       ├── GetAllContatos/
│       └── GetContatoById/
│
├── Contatos.Dominio/          # Camada de Domain (Negocio)
│   ├── Entidades/             # Entidades do dominio
│   ├── Dtos/                  # Transfer objects
│   ├── Interfaces/            # Contratos de repositorio
│   └── ObjetosDeValor/        # Value Objects
│
├── Contatos.Infra/            # Camada de Infrastructure (Infraestrutura)
│   ├── Contexto/              # DbContext EF Core
│   ├── Migrations/            # Migrations do banco
│   ├── Repositorio/           # Implementacao dos repositórios
│   └── Scripts/               # Scripts SQL
│
└── Contatos.Teste/            # Camada de Testes
    ├── Aplicacao/             # Testes de aplicacao
    └── Dominio/               # Testes de dominio
```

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

**Swagger (ambiente de desenvolvimento):**
- URL: `http://localhost:5103/swagger`
- Formato: OpenAPI 3.0
- Recursos: Teste direto dos endpoints, visualizacao de schemas, autenticacao (se configurada)

## 🧪 Testes Automatizados

O projeto inclui testes automatizados para validar as regras de negocio e casos de uso:

```bash
# Executar todos os testes
dotnet test

# Executar com relatorio de cobertura
dotnet test --collect:"XPlat Code Coverage"
```

## 📚 Conceitos Aplicados

### Domain-Driven Design (DDD)

- **Entidades**: Objetos com identidade unica (ex: `Contato`)
- **Value Objects**: Objetos definidos por atributos (ex: `Email`, `Telefone`)
- **Aggregate Root**: Entidade que representa um conjunto de objetos relacionados
- **Domain Services**: Lógica de negócio que não pertence a uma única entidade
- **Repository Pattern**: Abstração do acesso a dados
- **Domain Events**: Notificações de eventos importantes no domínio

### Clean Architecture

- **Camada de Domínio**: Contém as regras de negócio centrais
- **Camada de Aplicação**: Orquestra as operações do domínio
- **Camada de Infraestrutura**: Implementa as interfaces definidas no domínio
- **Camada de Apresentação**: Expõe a API para clientes externos

### Princípios SOLID

- **S**ingle Responsibility: Cada classe tem uma unica responsabilidade
- **O**pen/Closed: Aberto para extensao, fechado para modificacao
- **L**iskov Substitution: Subtipos devem substituir seus baseados
- **I**nterface Segregation: Interfaces especificas em vez de uma geral
- **D**ependency Inversion: Dependencia de abstracoes, nao de concretos

## 🛠️ Tecnologias Utilizadas

- **.NET 8**: Framework moderno e performatico
- **ASP.NET Core**: Framework para construcao de APIs
- **Entity Framework Core**: ORM para acesso a dados
- **SQL Server**: Banco de dados relacional
- **MediatR**: Implementacao do pattern Mediator
- **Ardalis.Result**: Padronizacao de respostas
- **FluentValidation**: Validacao de objetos
- **AutoMapper**: Mapeamento de objetos

## 📝 Notas Importantes

- A API utiliza **soft delete** para desativacao (campo `ativo`)
- A exclusao permanente (hard delete) tambem esta disponivel
- Todas as datas sao tratadas no formato ISO 8601 (YYYY-MM-DD)
- IDs sao gerados usando GUIDs para garantir unicidade global
- A API retorna padroes de erro consistentes em caso de falha

## 📄 Licença

Este projeto foi desenvolvido como teste tecnico e está disponivel para fins educacionais.

---

**Desenvolvido por:** Jackson Willer  
**Data:** Abril 2026  
**Versao:** 1.0.0

### 6. Rodar testes automatizados

Na pasta `Back`:

```bash
dotnet test
```