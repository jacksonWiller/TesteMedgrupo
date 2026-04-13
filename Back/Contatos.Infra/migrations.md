# Script para Gerenciamento de Migrações do Entity Framework Core

```bash
# Navegue até o diretório do projeto API
cd C:\Users\jacksonw\Desktop\TesteMedgrupo\Back\Contatos.Api

# Reverter todas as migrações
dotnet ef database update 0 --project "..\Contatos.Infra\Contatos.Infra.csproj" --startup-project "Contatos.Api.csproj" --context Contatos.Infra.Contexto.ContatoContext --configuration Debug

# Reaplicar as migrações existentes
dotnet ef database update --project "..\Contatos.Infra\Contatos.Infra.csproj" --startup-project "Contatos.Api.csproj" --context Contatos.Infra.Contexto.ContatoContext --configuration Debug
```

Para remover todas as migrações e criar uma nova:

```bash
# Remova todas as migrações
dotnet ef migrations remove --project "..\Contatos.Infra\Contatos.Infra.csproj" --startup-project "Contatos.Api.csproj" --context Contatos.Infra.Contexto.ContatoContext --configuration Debug

# Adicione uma nova migração inicial
dotnet ef migrations add Initial --project "..\Contatos.Infra\Contatos.Infra.csproj" --startup-project "Contatos.Api.csproj" --context Contatos.Infra.Contexto.ContatoContext --configuration Debug

# Atualize o banco de dados
dotnet ef database update --project "..\Contatos.Infra\Contatos.Infra.csproj" --startup-project "Contatos.Api.csproj" --context Contatos.Infra.Contexto.ContatoContext --configuration Debug
```

Nota: Certifique-se de que a ferramenta `dotnet ef` esteja instalada. Se não estiver, você pode instalá-la usando:

```bash
dotnet tool install --global dotnet-ef
```

Também certifique-se de que o Microsoft.EntityFrameworkCore.Design está instalado no projeto de inicialização.