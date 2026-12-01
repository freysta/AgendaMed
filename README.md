# AgendaMed

Sistema de agendamento de consultas em Blazor Server (.NET 10) com MySQL e Entity Framework Core. Trabalho final da disciplina. A proposta está em [PROPOSTA.md](PROPOSTA.md).

## Como rodar

1. Tenha o MySQL rodando em `localhost:3306`.
2. Em `AgendaMed/appsettings.json`, troque `User=root;Password=root` pelo usuário e senha do seu MySQL (não suba sua senha no commit).
3. Na pasta da solução, crie o banco pela migration:
   ```
   dotnet tool restore
   dotnet ef database update --project AgendaMed
   ```
4. Rode o projeto `AgendaMed` pelo Rider/Visual Studio (perfil `http`).

Mudou um model? Gere uma migration nova: `dotnet ef migrations add NomeDaMudanca --project AgendaMed` e depois `dotnet ef database update --project AgendaMed`.

## Como o projeto está organizado

| Pasta | O que tem |
|---|---|
| `Components/Models` | `Paciente`, `Medico`, `Consulta` com as validações (DataAnnotations) |
| `Data/AppDbContext.cs` | Tabelas e relações do EF Core |
| `Components/Pages` | Páginas com `@page`. **Só as páginas acessam o banco** (`@inject AppDbContext Db`) |
| `Components` | Componentes reutilizáveis: `Cartao` (ChildContent), `TabelaPacientes` ([Parameter]), `FormPaciente` (EventCallback) |
| `Migrations` | Gerado pelo `dotnet ef`, não editar à mão |

Siga o padrão de `Pacientes.razor` + `FormPaciente.razor` + `TabelaPacientes.razor` nas telas novas.

## Divisão de tarefas

Cada integrante explica na apresentação o código que fez.

### Feito: base do projeto
- [x] Projeto Blazor Server com Bootstrap e NavMenu do tema
- [x] MySQL + EF Core, string de conexão no `appsettings.json`
- [x] Models `Paciente`, `Medico`, `Consulta` e as relações (migration `CriacaoInicial`)
- [x] Página inicial com a quantidade de registros
- [x] Pacientes: cadastrar e listar
- [x] Componentes `Cartao`, `FormPaciente`, `TabelaPacientes`

### Integrante 2: Médicos e CRUD de Pacientes
- [ ] Tela `/medicos`: cadastrar e listar (`FormMedico` + `TabelaMedicos`, igual Pacientes)
- [ ] Pacientes: editar e excluir (completa o CRUD)
- [ ] Componente `BotaoExcluir` com confirmação, avisando a página por `EventCallback`, usado em Pacientes e Consultas
- [ ] Link de Médicos no NavMenu

### Integrante 3: Consultas
- [ ] Tela `/consultas`: cadastrar (escolher paciente e médico em `InputSelect`) e listar mostrando o **nome** do paciente e do médico (`Include`), editar e excluir
- [ ] Tela `/consultas/{id:int}` com os detalhes de uma consulta
- [ ] Link de Consultas no NavMenu
- [ ] Dados de exemplo para a apresentação
