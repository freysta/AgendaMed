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

O provedor utilizado é `MySql.EntityFrameworkCore` 10.0.12, configurado com `UseMySQL`. A migration `CriacaoInicial` já cria as tabelas `Pacientes`, `Medicos` e `Consultas`, seus índices e relacionamentos. O comando `database update` acima cria o banco configurado na conexão, se ele ainda não existir e o usuário tiver permissão, e aplica as migrations pendentes.

O script equivalente está em `AgendaMed/Migrations/CriacaoInicial.sql`. Para executá-lo manualmente, crie e selecione um banco vazio antes; o script cria as tabelas, mas não contém `CREATE DATABASE` nem `USE`. Para regenerar o script:

```sh
dotnet ef migrations script 0 CriacaoInicial --project AgendaMed --output AgendaMed/Migrations/CriacaoInicial.sql
```

## Como o projeto está organizado

| Pasta | O que tem |
|---|---|
| `Components/Models` | `Paciente`, `Medico`, `Consulta` com as validações (DataAnnotations) |
| `Data/AppDbContext.cs` | Tabelas e relações do EF Core |
| `Components/Pages` | Páginas com `@page`. **Só as páginas acessam o banco**; os CRUDs usam `IDbContextFactory<AppDbContext>` para criar um contexto por operação |
| `Components` | Componentes reutilizáveis: `CabecalhoPagina` e `Cartao` (ChildContent), `TabelaPacientes` ([Parameter]), `FormPaciente` (EventCallback) |
| `Migrations` | Gerado pelo `dotnet ef`, não editar à mão |

**Visual:** siga o [DESIGN.md](DESIGN.md) (cores, botões, formulários, tabelas e modelos de tela).

Siga o padrão de `Pacientes.razor` + `FormPaciente.razor` + `TabelaPacientes.razor` nas telas novas.

## Conferência manual do CRUD

Com o MySQL configurado e as migrations aplicadas:

1. Em `/pacientes` e `/medicos`, tente salvar campos vazios ou com formatos inválidos: as mensagens de validação devem impedir o cadastro.
2. Cadastre um registro válido, busque pelo nome e confira os dados na lista.
3. Clique em **Editar**, altere os dados e salve. Confira a atualização na lista e depois de recarregar a página.
4. Edite novamente e clique em **Cancelar**. Cadastre outro registro e recarregue a lista: as alterações canceladas não devem aparecer.
5. Clique em **Excluir** e depois em **Não**: o registro deve permanecer. Repita com **Sim**: um registro sem consultas deve ser removido.
6. Com uma consulta de exemplo vinculada no banco, tente excluir seu paciente e seu médico: ambos devem permanecer, com uma mensagem explicando o bloqueio.
7. Acesse `/pacientes/editar/0` e `/medicos/editar/0`: as páginas devem informar que o registro não foi encontrado e oferecer a opção de voltar.

## Divisão de tarefas

Cada integrante explica na apresentação o código que fez.

### Feito: base do projeto
- [x] Projeto Blazor Server com Bootstrap e NavMenu do tema
- [x] MySQL + EF Core, string de conexão no `appsettings.json`
- [x] Models `Paciente`, `Medico`, `Consulta` e as relações (migration `CriacaoInicial`)
- [x] Página inicial com a quantidade de registros
- [x] Pacientes: cadastrar e listar
- [x] Componentes `Cartao`, `CabecalhoPagina`, `FormPaciente`, `TabelaPacientes`
- [x] Padrão visual ([DESIGN.md](DESIGN.md))

### Integrante 2: CRUD de Médicos e Pacientes
- [x] Tela `/medicos`: cadastrar, listar, buscar, editar e excluir (`FormMedico` + `TabelaMedicos`)
- [x] Pacientes: editar e excluir (completa o CRUD)
- [x] Edição em `/pacientes/editar/{id:int}` e `/medicos/editar/{id:int}`, com cancelamento sem persistir alterações
- [x] Componente `BotaoExcluir` com confirmação e `EventCallback`, usado em Pacientes e Médicos e disponível para Consultas
- [x] Bloqueio de exclusão de pacientes e médicos com consultas vinculadas
- [x] Link de Médicos no NavMenu

### Integrante 3: Consultas
- [x] Integrar o componente `BotaoExcluir` na tela de Consultas
- [x] Tela `/consultas`: cadastrar (escolher paciente e médico em `InputSelect`) e listar mostrando o **nome** do paciente e do médico (`Include`), editar e excluir
- [x] Tela `/consultas/{id:int}` com os detalhes de uma consulta
- [x] Link de Consultas no NavMenu
- [ ] Ensaiar os dados de exemplo da apresentação
