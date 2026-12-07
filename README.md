# Cadastro de professores — Uniaraxá

Implementação em C# baseada no [projeto da aula](https://github.com/1bertomelo/2026_2_Uniaraxa), com a entidade `Teacher` persistida na tabela `dbo.Teachers` do SQL Server e cinco operações completas nas camadas Domain, Infra, Service e API.

## O que foi feito

1. A estrutura inicial da aula foi importada para este repositório pessoal.
2. Uma chave excedente em `StudentService.cs` foi removida para corrigir a sintaxe do projeto original.
3. `Teacher` foi criado com `Id`, `Name`, `Email` (JSON: `eMail`), `UrlLattes` (JSON: `urlLattes`) e `DataAdmissao` (JSON: `dataAdmissao`).
4. `ITeacherRepository` e `TeacherRepository` implementam inserção, atualização, listagem, busca por ID e remoção com ADO.NET (`Microsoft.Data.SqlClient`) e comandos parametrizados, no mesmo padrão do `StudentRepository` da aula.
5. `ITeacherService` e `TeacherService` fazem a ligação entre a API e o repositório.
6. `TeacherController` expõe os cinco endpoints HTTP. O `Program.cs` lê a connection string `DefaultConnection` e registra as dependências.
7. A atualização "ajustes BD" da aula foi trazida para cá: `StudentRepository` com SQL Server, `appsettings.json` e o script `CreateStudents.sql`.

## Requisitos e execução

Instale o **SDK do .NET 10** e tenha um SQL Server acessível.

### Banco de dados

Crie o banco `Uniaraxa` e execute os scripts de `Uniaraxa.Infra/Scripts`:

```powershell
sqlcmd -S localhost -E -C -Q "IF DB_ID('Uniaraxa') IS NULL CREATE DATABASE Uniaraxa;"
sqlcmd -S localhost -E -C -d Uniaraxa -i Uniaraxa.Infra/Scripts/CreateStudents.sql
sqlcmd -S localhost -E -C -d Uniaraxa -i Uniaraxa.Infra/Scripts/CreateTeachers.sql
```

Tabela `dbo.Teachers`: `Id INT IDENTITY` (PK), `Name NVARCHAR(200)`, `Email NVARCHAR(320)`, `UrlLattes NVARCHAR(500)`, `DataAdmissao DATE`.

A connection string fica em `Uniaraxa.API/appsettings.json` (`ConnectionStrings:DefaultConnection`, autenticação integrada do Windows em `localhost`). Ajuste-a se o seu servidor for outro.

### API

Na raiz do repositório:

```powershell
dotnet restore Uniaraxa.slnx
dotnet build Uniaraxa.slnx
dotnet run --project Uniaraxa.API --urls http://localhost:5000
```

O workflow `.github/workflows/build.yml` sobe um SQL Server em container, cria as tabelas e executa restore, build e um teste HTTP das cinco operações com .NET 10 a cada push em `main` e em pull requests.

Na configuração de desenvolvimento, o documento OpenAPI fica em `/openapi/v1.json`.

## API de Teacher

| Operação | Método e rota | Resultado |
| --- | --- | --- |
| Inserir | `POST /api/teacher` | `201 Created`, com `Location` e o professor criado |
| Listar todos | `GET /api/teacher` | `200 OK`, inclusive lista vazia |
| Buscar por ID | `GET /api/teacher/{id}` | `200 OK` ou `404 Not Found` |
| Atualizar | `PUT /api/teacher/{id}` | `204 No Content`, `400 Bad Request` ou `404 Not Found` |
| Remover | `DELETE /api/teacher/{id}` | `204 No Content` ou `404 Not Found` |

Exemplo de corpo para `POST` (o servidor atribui o `id`):

```json
{
  "name": "Ana Silva",
  "eMail": "ana.silva@example.com",
  "urlLattes": "https://lattes.cnpq.br/1234567890123456",
  "dataAdmissao": "2026-02-01"
}
```

Exemplo de uso:

```powershell
curl.exe -i -X POST http://localhost:5000/api/teacher -H "Content-Type: application/json" -d '{"name":"Ana Silva","eMail":"ana.silva@example.com","urlLattes":"https://lattes.cnpq.br/1234567890123456","dataAdmissao":"2026-02-01"}'
curl.exe -i http://localhost:5000/api/teacher
curl.exe -i http://localhost:5000/api/teacher/1
curl.exe -i -X PUT http://localhost:5000/api/teacher/1 -H "Content-Type: application/json" -d '{"id":1,"name":"Ana Souza","eMail":"ana.souza@example.com","urlLattes":"https://lattes.cnpq.br/1234567890123456","dataAdmissao":"2026-02-01"}'
curl.exe -i -X DELETE http://localhost:5000/api/teacher/1
```

`name`, `eMail` e `urlLattes` são obrigatórios; `eMail` precisa ter formato de e-mail e `urlLattes` precisa ser uma URL válida. `dataAdmissao` precisa ser uma data ISO (`AAAA-MM-DD`). Na atualização, se o corpo trouxer `id`, ele deve corresponder ao ID da rota.

## Histórico de commits

Cada etapa foi registrada em um commit próprio: importação do projeto da aula, correção da sintaxe existente, implementação das camadas de Teacher, exposição dos endpoints, documentação, verificação de build e persistência em SQL Server.

## Referências

- [Projeto da aula](https://github.com/1bertomelo/2026_2_Uniaraxa)
- [APIs com controllers no ASP.NET Core](https://learn.microsoft.com/aspnet/core/web-api/?view=aspnetcore-10.0)
- [Injeção de dependências no ASP.NET Core](https://learn.microsoft.com/aspnet/core/fundamentals/dependency-injection?view=aspnetcore-10.0)
