# Roteiro do AgendaMed

Tudo o que falta fazer, em ordem, com o código no padrão do projeto. Todo o código daqui foi compilado e testado (cadastro, validação, listagem com nomes, detalhes, edição, exclusão e bloqueio de exclusão).

**Não copie sem ler.** Na apresentação, cada um explica o próprio código: o que faz, como funciona e por que foi escrito assim. Cada passo diz o porquê para isso.

## 1. Antes de começar

1. Aceite o convite do repositório e clone:
   ```
   git clone https://github.com/freysta/AgendaMed.git
   ```
2. Confira se o Git está com o **seu** nome e e-mail (o mesmo e-mail da sua conta do GitHub):
   ```
   git config --global user.name
   git config --global user.email
   ```
3. No `AgendaMed/appsettings.json`, troque `User=root;Password=root` pelos dados do seu MySQL. **Nunca commite a sua senha.** Antes de cada commit, rode `git status`: se aparecer `appsettings.json`, desfaça com `git restore AgendaMed/appsettings.json` antes do `git add`.
4. Crie o banco:
   ```
   dotnet tool restore
   dotnet ef database update --project AgendaMed
   ```
5. Crie a sua branch a partir da `main` atualizada:
   ```
   git checkout main
   git pull
   git checkout -b parte-1-medicos      (Integrante 2)
   git checkout -b parte-2-consultas    (Integrante 3)
   ```
6. Ao terminar: `git push -u origin <sua-branch>` e abra um Pull Request para a `main` no GitHub.

**Nenhuma das partes muda os models nem cria migration.** As tabelas `Medicos` e `Consultas` já existem no banco. Se alguém precisar mudar um model, avise o grupo antes.

## 2. Padrões de código (siga sempre)

| Regra | Exemplo no projeto |
|---|---|
| Models ficam em `Components/Models`, com `namespace` em bloco `{ }` e validação por DataAnnotations com mensagem em português | `Paciente.cs` |
| Componentes reutilizáveis ficam na raiz de `Components` | `Cartao.razor`, `FormPaciente.razor` |
| Páginas ficam em `Components/Pages`, com `@page` no topo | `Pacientes.razor` |
| **Só a página acessa o banco** (`@inject AppDbContext Db`). Componente recebe dados por `[Parameter]` e avisa a página por `EventCallback` | `Pacientes.razor` + `FormPaciente.razor` |
| Formulário: componente `Form<Entidade>` com `EditForm`, `DataAnnotationsValidator` e `OnSalvar` (`EventCallback<Entidade>`) | `FormPaciente.razor` |
| Tabela: componente `Tabela<Entidades>` com `[Parameter] List<Entidade>` | `TabelaPacientes.razor` |
| No `@code`: campos `private` em camelCase (`pacientes`, `mensagem`); métodos em PascalCase com verbo em português (`CarregarPacientes`, `AdicionarPaciente`, `ExcluirPaciente`) | `Pacientes.razor` |
| Leitura do banco sempre `async` (`ToListAsync`, `FindAsync`, `SaveChangesAsync`) | `Pacientes.razor` |
| Visual conforme o [DESIGN.md](DESIGN.md): `CabecalhoPagina` no topo, conteúdo em `Cartao`, classes de botão da tabela de lá | todas as telas |
| Comentário só para explicar o **porquê**, em uma linha | `// O formulário só valida e avisa o pai...` |
| Commits pequenos, um por passo, mensagem curta em português começando com verbo: "Adiciona...", "Permite...", "Corrige..." | passos abaixo |

## 3. Requisitos do professor e onde ficam

| Requisito | Onde |
|---|---|
| Página inicial com nome, finalidade e resumo | `Home.razor` (feito) |
| 2 telas de cadastro com `@page` próprio | `/pacientes`, `/medicos`, `/consultas` |
| Tela de listagem | as mesmas três |
| Parâmetro na rota | `/consultas/{Id:int}` (detalhes) e as telas de editar |
| 3 componentes reutilizados | `Cartao` e `CabecalhoPagina` (todas as telas), `BotaoExcluir` (Pacientes e Consultas), `FormPaciente` e `FormConsulta` (cadastrar e editar) |
| ChildContent | `Cartao`, `CabecalhoPagina`, botão Cancelar dentro do `FormPaciente`/`FormConsulta` |
| [Parameter] | `TabelaPacientes`, `TabelaMedicos`, `TabelaConsultas`, `FormConsulta` (listas) |
| EventCallback | `FormPaciente`, `FormMedico`, `FormConsulta`, `BotaoExcluir`, `OnExcluir` das tabelas |
| Componentes não acessam o banco | nenhum componente tem `@inject AppDbContext` |
| Validação além de obrigatório | CPF, telefone e CRM (formato), e-mail, tamanho mínimo e máximo |
| 3 tabelas relacionadas por migration | `Paciente`, `Medico`, `Consulta` (feito) |
| String de conexão no `appsettings.json` | feito |
| CRUD completo em uma entidade | Pacientes e Consultas (partes 1 e 2) |
| Cadastrar e listar na outra | Médicos (parte 1) |
| Mostrar o nome do relacionado, não o Id | `TabelaConsultas` e detalhes (parte 2, com `Include`) |
| Dados continuam ao reiniciar | MySQL (feito) |

## 4. Parte 1 (Integrante 2): Médicos e CRUD de Pacientes

Faça o **Passo 1 primeiro e abra o Pull Request dele logo**: a Parte 2 usa o `BotaoExcluir`.

### Passo 1: Componente BotaoExcluir

Botão que pede confirmação antes de excluir. Ele **não exclui nada**: só avisa quem o usa por `EventCallback` (`OnConfirmar`). Por isso serve para qualquer tabela. O campo `confirmando` troca o botão "Excluir" pelos botões "Sim" e "Não".

**Crie `Components/BotaoExcluir.razor`:**

```razor
@if (!confirmando)
{
    <button type="button" class="btn btn-sm btn-outline-danger" @onclick="() => confirmando = true">Excluir</button>
}
else
{
    <span class="text-danger small me-1">Excluir?</span>
    <button type="button" class="btn btn-sm btn-danger" @onclick="Confirmar">Sim</button>
    <button type="button" class="btn btn-sm btn-outline-secondary" @onclick="() => confirmando = false">Não</button>
}

@code {
    [Parameter]
    public EventCallback OnConfirmar { get; set; }

    private bool confirmando;

    private async Task Confirmar()
    {
        confirmando = false;
        // O botão só avisa; quem exclui do banco é a página
        await OnConfirmar.InvokeAsync();
    }
}
```

**Teste:** compila (ainda não aparece em nenhuma tela). Depois do commit: `git push -u origin parte-1-medicos` e abra o PR, avisando o Integrante 3.

**Commit:**
```
git add -A
git commit -m "Adiciona componente BotaoExcluir com confirmacao"
```

### Passo 2: Formulário e tabela de médicos

Mesma ideia do `FormPaciente` e da `TabelaPacientes`: o formulário valida (o CRM tem formato `123456/RO`, regra que está no model `Medico`) e entrega o médico à página por `OnSalvar`; a tabela só recebe a lista por `[Parameter]`.

**Crie `Components/FormMedico.razor`:**

```razor
<EditForm Model="medico" OnValidSubmit="HandleValidSubmit">
    <DataAnnotationsValidator />

    <div class="mb-3">
        <label class="form-label" for="form-med-nome">Nome</label>
        <InputText id="form-med-nome" class="form-control" @bind-Value="medico.Nome" />
        <ValidationMessage For="@(() => medico.Nome)" class="text-danger" />
    </div>

    <div class="mb-3">
        <label class="form-label" for="form-med-crm">CRM</label>
        <InputText id="form-med-crm" class="form-control" placeholder="123456/RO" @bind-Value="medico.Crm" />
        <ValidationMessage For="@(() => medico.Crm)" class="text-danger" />
    </div>

    <div class="mb-3">
        <label class="form-label" for="form-med-esp">Especialidade</label>
        <InputText id="form-med-esp" class="form-control" @bind-Value="medico.Especialidade" />
        <ValidationMessage For="@(() => medico.Especialidade)" class="text-danger" />
    </div>

    <button type="submit" class="btn btn-primary">Salvar médico</button>
</EditForm>

@code {
    [Parameter]
    public EventCallback<Medico> OnSalvar { get; set; }

    private Medico medico = new();

    private async Task HandleValidSubmit()
    {
        await OnSalvar.InvokeAsync(medico);
        medico = new Medico();
    }
}
```

**Crie `Components/TabelaMedicos.razor`:**

```razor
<div class="table-responsive">
    <table class="table table-hover align-middle mb-0">
        <thead>
            <tr>
                <th scope="col">Nome</th>
                <th scope="col">CRM</th>
                <th scope="col">Especialidade</th>
            </tr>
        </thead>
        <tbody>
            @foreach (var m in Medicos)
            {
                <tr>
                    <td>@m.Nome</td>
                    <td>@m.Crm</td>
                    <td>@m.Especialidade</td>
                </tr>
            }
        </tbody>
    </table>
</div>

@code {
    [Parameter]
    public List<Medico> Medicos { get; set; } = new();
}
```

**Teste:** compila.

**Commit:**
```
git add -A
git commit -m "Adiciona formulario e tabela de medicos"
```

### Passo 3: Tela de médicos

A página é quem fala com o banco: carrega a lista em `OnInitializedAsync`, e quando o `FormMedico` avisa (`AdicionarMedico`) ela grava com `SaveChangesAsync` e recarrega a lista.

**Crie `Components/Pages/Medicos.razor`:**

```razor
@page "/medicos"
@inject AppDbContext Db

<CabecalhoPagina Titulo="Médicos" Subtitulo="Profissionais que atendem na clínica." />

@if (mensagem != null)
{
    <div class="alert alert-success alert-dismissible" role="status">
        @mensagem
        <button type="button" class="btn-close" aria-label="Fechar" @onclick="() => mensagem = null"></button>
    </div>
}

<div class="row g-4">
    <div class="col-lg-4">
        <Cartao Titulo="Cadastrar médico">
            <FormMedico OnSalvar="AdicionarMedico" />
        </Cartao>
    </div>
    <div class="col-lg-8">
        <Cartao Titulo="Médicos cadastrados">
            @if (medicos.Count == 0)
            {
                <p class="text-muted text-center py-4 mb-0">Nenhum médico cadastrado.</p>
            }
            else
            {
                <TabelaMedicos Medicos="medicos" />
            }
        </Cartao>
    </div>
</div>

@code {
    private List<Medico> medicos = new();
    private string? mensagem;

    protected override async Task OnInitializedAsync()
    {
        await CarregarMedicos();
    }

    private async Task CarregarMedicos()
    {
        medicos = await Db.Medicos.OrderBy(m => m.Nome).ToListAsync();
    }

    private async Task AdicionarMedico(Medico novoMedico)
    {
        Db.Medicos.Add(novoMedico);
        await Db.SaveChangesAsync();
        await CarregarMedicos();
        mensagem = $"Médico {novoMedico.Nome} cadastrado.";
    }
}
```

**Teste:** abra `/medicos`. Envie vazio (aparecem as mensagens), tente o CRM `12345` (aparece "Use o formato 123456/RO."), depois cadastre com `12345/RO`. Reinicie o app: o médico continua lá.

**Commit:**
```
git add -A
git commit -m "Adiciona tela de cadastro e listagem de medicos"
```

### Passo 4: Médicos no menu

Cada tela nova ganha um item no menu lateral.

**Em `Components/Layout/NavMenu.razor`, troque a linha do comentário `@* Médicos e Consultas... *@` por:**

```razor
        <div class="nav-item px-3">
            <NavLink class="nav-link" href="medicos">
                <span class="bi bi-list-nested-nav-menu" aria-hidden="true"></span> Médicos
            </NavLink>
        </div>
```

**Teste:** o item aparece e leva para `/medicos`.

**Commit:**
```
git add -A
git commit -m "Adiciona Medicos ao menu"
```

### Passo 5: Excluir paciente

A tabela ganha a coluna de ações com o `BotaoExcluir` e repassa o aviso para a página por um novo `EventCallback<Paciente> OnExcluir`. A página exclui do banco. Antes de excluir, ela confere se o paciente tem consulta: o `AppDbContext` usa `DeleteBehavior.Restrict`, então o banco recusaria e o app daria erro. Em vez disso, mostramos uma mensagem.

O link "Editar" já entra aqui; a tela dele é o Passo 7.

**Substitua **todo** o `Components/TabelaPacientes.razor` por:**

```razor
<div class="table-responsive">
    <table class="table table-hover align-middle mb-0">
        <thead>
            <tr>
                <th scope="col">Nome</th>
                <th scope="col">CPF</th>
                <th scope="col">E-mail</th>
                <th scope="col">Telefone</th>
                <th scope="col" class="text-end">Ações</th>
            </tr>
        </thead>
        <tbody>
            @foreach (var p in Pacientes)
            {
                <tr>
                    <td>@p.Nome</td>
                    <td>@p.Cpf</td>
                    <td>@p.Email</td>
                    <td>@p.Telefone</td>
                    <td class="text-end">
                        <a class="btn btn-sm btn-outline-primary" href="pacientes/editar/@p.Id">Editar</a>
                        <BotaoExcluir OnConfirmar="() => OnExcluir.InvokeAsync(p)" />
                    </td>
                </tr>
            }
        </tbody>
    </table>
</div>

@code {
    [Parameter]
    public List<Paciente> Pacientes { get; set; } = new();

    [Parameter]
    public EventCallback<Paciente> OnExcluir { get; set; }
}
```

**Substitua **todo** o `Components/Pages/Pacientes.razor` por:**

```razor
@page "/pacientes"
@inject AppDbContext Db

<CabecalhoPagina Titulo="Pacientes" Subtitulo="Cadastro das pessoas atendidas pela clínica." />

@if (mensagem != null)
{
    <div class="alert alert-success alert-dismissible" role="status">
        @mensagem
        <button type="button" class="btn-close" aria-label="Fechar" @onclick="() => mensagem = null"></button>
    </div>
}

@if (erro != null)
{
    <div class="alert alert-danger alert-dismissible" role="alert">
        @erro
        <button type="button" class="btn-close" aria-label="Fechar" @onclick="() => erro = null"></button>
    </div>
}

<div class="row g-4">
    <div class="col-lg-4">
        <Cartao Titulo="Cadastrar paciente">
            <FormPaciente OnSalvar="AdicionarPaciente" />
        </Cartao>
    </div>
    <div class="col-lg-8">
        <Cartao Titulo="Pacientes cadastrados">
            @if (pacientes.Count == 0)
            {
                <p class="text-muted text-center py-4 mb-0">Nenhum paciente cadastrado.</p>
            }
            else
            {
                <TabelaPacientes Pacientes="pacientes" OnExcluir="ExcluirPaciente" />
            }
        </Cartao>
    </div>
</div>

@code {
    private List<Paciente> pacientes = new();
    private string? mensagem;
    private string? erro;

    protected override async Task OnInitializedAsync()
    {
        await CarregarPacientes();
    }

    private async Task CarregarPacientes()
    {
        pacientes = await Db.Pacientes.OrderBy(p => p.Nome).ToListAsync();
    }

    private async Task AdicionarPaciente(Paciente novoPaciente)
    {
        Db.Pacientes.Add(novoPaciente);
        await Db.SaveChangesAsync();
        await CarregarPacientes();
        mensagem = $"Paciente {novoPaciente.Nome} cadastrado.";
    }

    private async Task ExcluirPaciente(Paciente paciente)
    {
        mensagem = null;
        erro = null;

        // O banco não deixa apagar paciente com consulta (DeleteBehavior.Restrict)
        if (await Db.Consultas.AnyAsync(c => c.PacienteId == paciente.Id))
        {
            erro = $"{paciente.Nome} tem consultas marcadas. Exclua as consultas antes.";
            return;
        }

        Db.Pacientes.Remove(paciente);
        await Db.SaveChangesAsync();
        await CarregarPacientes();
        mensagem = $"Paciente {paciente.Nome} excluído.";
    }
}
```

**Teste:** cadastre um paciente, clique em Excluir, depois em Não (nada acontece), depois Excluir e Sim (some da lista).

**Commit:**
```
git add -A
git commit -m "Permite excluir paciente"
```

### Passo 6: FormPaciente reaproveitado na edição

Para não ter dois formulários iguais, o `FormPaciente` passa a receber um `Paciente` opcional por `[Parameter]`. Se vier um (tela de editar), o formulário mostra os dados dele; se não vier (tela de cadastro), começa vazio. Isso é feito em `OnInitialized`. Também ganha `ChildContent`, para a tela de editar colocar um botão "Cancelar" ao lado do Salvar.

**Substitua **todo** o `Components/FormPaciente.razor` por:**

```razor
<EditForm Model="paciente" OnValidSubmit="HandleValidSubmit">
    <DataAnnotationsValidator />

    <div class="mb-3">
        <label class="form-label" for="form-pac-nome">Nome</label>
        <InputText id="form-pac-nome" class="form-control" @bind-Value="paciente.Nome" />
        <ValidationMessage For="@(() => paciente.Nome)" class="text-danger" />
    </div>

    <div class="mb-3">
        <label class="form-label" for="form-pac-cpf">CPF</label>
        <InputText id="form-pac-cpf" class="form-control" placeholder="000.000.000-00" @bind-Value="paciente.Cpf" />
        <ValidationMessage For="@(() => paciente.Cpf)" class="text-danger" />
    </div>

    <div class="mb-3">
        <label class="form-label" for="form-pac-email">E-mail</label>
        <InputText id="form-pac-email" class="form-control" @bind-Value="paciente.Email" />
        <ValidationMessage For="@(() => paciente.Email)" class="text-danger" />
    </div>

    <div class="mb-3">
        <label class="form-label" for="form-pac-tel">Telefone</label>
        <InputText id="form-pac-tel" class="form-control" placeholder="(00) 00000-0000" @bind-Value="paciente.Telefone" />
        <ValidationMessage For="@(() => paciente.Telefone)" class="text-danger" />
    </div>

    <button type="submit" class="btn btn-primary">Salvar paciente</button>
    @ChildContent
</EditForm>

@code {
    // Na tela de editar, a página passa o paciente que veio do banco
    [Parameter]
    public Paciente? Paciente { get; set; }

    // Botões extras ao lado do Salvar (ex.: "Cancelar" na tela de editar)
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public EventCallback<Paciente> OnSalvar { get; set; }

    private Paciente paciente = new();

    protected override void OnInitialized()
    {
        paciente = Paciente ?? new Paciente();
    }

    private async Task HandleValidSubmit()
    {
        // O formulário só valida e avisa o pai; quem grava no banco é a página
        await OnSalvar.InvokeAsync(paciente);
        paciente = new Paciente();
    }
}
```

**Teste:** o cadastro em `/pacientes` continua funcionando igual.

**Commit:**
```
git add -A
git commit -m "Permite reaproveitar FormPaciente na edicao"
```

### Passo 7: Tela de editar paciente

Rota com parâmetro: `{Id:int}` vira a propriedade `[Parameter] public int Id`. A página busca o paciente com `FindAsync(Id)` e o passa ao `FormPaciente`. Como ele veio do próprio `Db`, o EF Core já acompanha as mudanças: no salvar basta `SaveChangesAsync()`, sem `Update`. Depois volta para a lista com `NavigationManager`.

**Crie `Components/Pages/PacienteEditar.razor`:**

```razor
@page "/pacientes/editar/{Id:int}"
@inject AppDbContext Db
@inject NavigationManager Navegacao

<CabecalhoPagina Titulo="Editar paciente" />

@if (carregando)
{
    <p class="text-muted">Carregando...</p>
}
else if (paciente == null)
{
    <div class="alert alert-warning">Paciente não encontrado.</div>
    <a class="btn btn-outline-secondary" href="pacientes">Voltar</a>
}
else
{
    <div class="row g-4">
        <div class="col-lg-6">
            <Cartao Titulo="Dados do paciente">
                <FormPaciente Paciente="paciente" OnSalvar="SalvarPaciente">
                    <a class="btn btn-outline-secondary ms-2" href="pacientes">Cancelar</a>
                </FormPaciente>
            </Cartao>
        </div>
    </div>
}

@code {
    [Parameter]
    public int Id { get; set; }

    private Paciente? paciente;
    private bool carregando = true;

    protected override async Task OnInitializedAsync()
    {
        paciente = await Db.Pacientes.FindAsync(Id);
        carregando = false;
    }

    private async Task SalvarPaciente(Paciente pacienteEditado)
    {
        // O paciente veio do Db, então o EF já sabe o que mudou: basta salvar
        await Db.SaveChangesAsync();
        Navegacao.NavigateTo("pacientes");
    }
}
```

**Teste:** na lista, clique em Editar, mude o telefone e salve. Volta para a lista com o dado novo. Teste também `/pacientes/editar/999` (mostra "Paciente não encontrado").

**Commit:**
```
git add -A
git commit -m "Adiciona tela de edicao de paciente"
```

Ao terminar: marque os seus itens no `README.md`, faça um commit "Atualiza tarefas da parte 1 no README", `git push` e abra o Pull Request.

## 5. Parte 2 (Integrante 3): Consultas

Comece pelos Passos 1 e 3. Antes do Passo 2, o `BotaoExcluir` (Parte 1, Passo 1) precisa estar na `main`: rode `git checkout main && git pull && git checkout parte-2-consultas && git merge main`.

### Passo 1: Formulário de consulta

Igual aos outros formulários, com duas diferenças:
- **Data e hora:** `InputDate` com `Type="InputDateType.DateTimeLocal"` mostra o seletor de data e hora do navegador.
- **Paciente e médico:** `InputSelect` ligado ao `PacienteId`/`MedicoId`. As listas chegam por `[Parameter]`, porque o componente não acessa o banco. A opção `0` é "Selecione...": o model tem `[Range(1, ...)]`, então deixar 0 mostra "Selecione o paciente.".

Assim como o `FormPaciente`, aceita uma `Consulta` opcional para a tela de editar e `ChildContent` para o botão Cancelar.

**Crie `Components/FormConsulta.razor`:**

```razor
<EditForm Model="consulta" OnValidSubmit="HandleValidSubmit">
    <DataAnnotationsValidator />

    <div class="mb-3">
        <label class="form-label" for="form-con-data">Data e hora</label>
        <InputDate id="form-con-data" class="form-control" Type="InputDateType.DateTimeLocal" @bind-Value="consulta.DataHora" />
        <ValidationMessage For="@(() => consulta.DataHora)" class="text-danger" />
    </div>

    <div class="mb-3">
        <label class="form-label" for="form-con-paciente">Paciente</label>
        <InputSelect id="form-con-paciente" class="form-select" @bind-Value="consulta.PacienteId">
            <option value="0">Selecione...</option>
            @foreach (var p in Pacientes)
            {
                <option value="@p.Id">@p.Nome</option>
            }
        </InputSelect>
        <ValidationMessage For="@(() => consulta.PacienteId)" class="text-danger" />
    </div>

    <div class="mb-3">
        <label class="form-label" for="form-con-medico">Médico</label>
        <InputSelect id="form-con-medico" class="form-select" @bind-Value="consulta.MedicoId">
            <option value="0">Selecione...</option>
            @foreach (var m in Medicos)
            {
                <option value="@m.Id">@m.Nome (@m.Especialidade)</option>
            }
        </InputSelect>
        <ValidationMessage For="@(() => consulta.MedicoId)" class="text-danger" />
    </div>

    <div class="mb-3">
        <label class="form-label" for="form-con-obs">Observações</label>
        <InputTextArea id="form-con-obs" class="form-control" rows="3" @bind-Value="consulta.Observacoes" />
        <ValidationMessage For="@(() => consulta.Observacoes)" class="text-danger" />
    </div>

    <button type="submit" class="btn btn-primary">Salvar consulta</button>
    @ChildContent
</EditForm>

@code {
    // As listas vêm da página: o componente não acessa o banco
    [Parameter]
    public List<Paciente> Pacientes { get; set; } = new();

    [Parameter]
    public List<Medico> Medicos { get; set; } = new();

    // Na tela de editar, a página passa a consulta que veio do banco
    [Parameter]
    public Consulta? Consulta { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public EventCallback<Consulta> OnSalvar { get; set; }

    private Consulta consulta = new();

    protected override void OnInitialized()
    {
        consulta = Consulta ?? new Consulta();
    }

    private async Task HandleValidSubmit()
    {
        await OnSalvar.InvokeAsync(consulta);
        consulta = new Consulta();
    }
}
```

**Teste:** compila.

**Commit:**
```
git add -A
git commit -m "Adiciona formulario de consulta"
```

### Passo 2: Tabela de consultas

Mostra `c.Paciente?.Nome` e `c.Medico?.Nome`, **nunca o Id** (exigência do professor). Isso só funciona porque a página carrega a consulta com `Include` (Passo 3). A data é formatada com `ToString("dd/MM/yyyy HH:mm")`. Os botões levam para detalhes, editar e excluir.

**Crie `Components/TabelaConsultas.razor`:**

```razor
<div class="table-responsive">
    <table class="table table-hover align-middle mb-0">
        <thead>
            <tr>
                <th scope="col">Data e hora</th>
                <th scope="col">Paciente</th>
                <th scope="col">Médico</th>
                <th scope="col" class="text-end">Ações</th>
            </tr>
        </thead>
        <tbody>
            @foreach (var c in Consultas)
            {
                <tr>
                    <td>@c.DataHora?.ToString("dd/MM/yyyy HH:mm")</td>
                    <td>@c.Paciente?.Nome</td>
                    <td>@c.Medico?.Nome <span class="text-muted small">(@c.Medico?.Especialidade)</span></td>
                    <td class="text-end">
                        <a class="btn btn-sm btn-outline-secondary" href="consultas/@c.Id">Detalhes</a>
                        <a class="btn btn-sm btn-outline-primary" href="consultas/editar/@c.Id">Editar</a>
                        <BotaoExcluir OnConfirmar="() => OnExcluir.InvokeAsync(c)" />
                    </td>
                </tr>
            }
        </tbody>
    </table>
</div>

@code {
    [Parameter]
    public List<Consulta> Consultas { get; set; } = new();

    [Parameter]
    public EventCallback<Consulta> OnExcluir { get; set; }
}
```

**Teste:** compila.

**Commit:**
```
git add -A
git commit -m "Adiciona tabela de consultas"
```

### Passo 3: Tela de consultas

A página carrega três listas: pacientes e médicos (para os selects do formulário) e as consultas. As consultas usam `.Include(c => c.Paciente).Include(c => c.Medico)`: sem o `Include`, o EF Core traz só os Ids e o nome sairia vazio. Se não houver paciente ou médico cadastrado, a página avisa em vez de mostrar o formulário.

**Crie `Components/Pages/Consultas.razor`:**

```razor
@page "/consultas"
@inject AppDbContext Db

<CabecalhoPagina Titulo="Consultas" Subtitulo="Agenda de consultas entre pacientes e médicos." />

@if (mensagem != null)
{
    <div class="alert alert-success alert-dismissible" role="status">
        @mensagem
        <button type="button" class="btn-close" aria-label="Fechar" @onclick="() => mensagem = null"></button>
    </div>
}

<div class="row g-4">
    <div class="col-lg-4">
        <Cartao Titulo="Marcar consulta">
            @if (pacientes.Count == 0 || medicos.Count == 0)
            {
                <p class="text-muted mb-0">Cadastre pelo menos um paciente e um médico antes de marcar consultas.</p>
            }
            else
            {
                <FormConsulta Pacientes="pacientes" Medicos="medicos" OnSalvar="AdicionarConsulta" />
            }
        </Cartao>
    </div>
    <div class="col-lg-8">
        <Cartao Titulo="Consultas marcadas">
            @if (consultas.Count == 0)
            {
                <p class="text-muted text-center py-4 mb-0">Nenhuma consulta marcada.</p>
            }
            else
            {
                <TabelaConsultas Consultas="consultas" OnExcluir="ExcluirConsulta" />
            }
        </Cartao>
    </div>
</div>

@code {
    private List<Consulta> consultas = new();
    private List<Paciente> pacientes = new();
    private List<Medico> medicos = new();
    private string? mensagem;

    protected override async Task OnInitializedAsync()
    {
        pacientes = await Db.Pacientes.OrderBy(p => p.Nome).ToListAsync();
        medicos = await Db.Medicos.OrderBy(m => m.Nome).ToListAsync();
        await CarregarConsultas();
    }

    private async Task CarregarConsultas()
    {
        // Include traz o Paciente e o Médico junto, para mostrar o nome e não o Id
        consultas = await Db.Consultas
            .Include(c => c.Paciente)
            .Include(c => c.Medico)
            .OrderBy(c => c.DataHora)
            .ToListAsync();
    }

    private async Task AdicionarConsulta(Consulta novaConsulta)
    {
        Db.Consultas.Add(novaConsulta);
        await Db.SaveChangesAsync();
        await CarregarConsultas();
        mensagem = "Consulta marcada.";
    }

    private async Task ExcluirConsulta(Consulta consulta)
    {
        Db.Consultas.Remove(consulta);
        await Db.SaveChangesAsync();
        await CarregarConsultas();
        mensagem = "Consulta excluída.";
    }
}
```

**Teste:** cadastre um paciente e um médico, abra `/consultas`, envie vazio (mensagens nos três campos obrigatórios), marque uma consulta. A tabela mostra os **nomes**. Exclua com Excluir e Sim.

**Commit:**
```
git add -A
git commit -m "Adiciona tela de cadastro e listagem de consultas"
```

### Passo 4: Consultas no menu

Item do menu para a tela nova.

**Em `Components/Layout/NavMenu.razor`, adicione depois do item de Médicos (se a Parte 1 ainda não entrou, depois do item de Pacientes):**

```razor
        <div class="nav-item px-3">
            <NavLink class="nav-link" href="consultas">
                <span class="bi bi-list-nested-nav-menu" aria-hidden="true"></span> Consultas
            </NavLink>
        </div>
```

**Teste:** o item aparece e leva para `/consultas`.

**Commit:**
```
git add -A
git commit -m "Adiciona Consultas ao menu"
```

### Passo 5: Tela de detalhes da consulta

É a tela com **parâmetro na rota** exigida pelo professor: `/consultas/{Id:int}`. Busca uma única consulta com `Include` e `FirstOrDefaultAsync(c => c.Id == Id)` e mostra os dados do paciente e do médico. Se o Id não existir, mostra "Consulta não encontrada".

**Crie `Components/Pages/ConsultaDetalhes.razor`:**

```razor
@page "/consultas/{Id:int}"
@inject AppDbContext Db

@if (carregando)
{
    <p class="text-muted">Carregando...</p>
}
else if (consulta == null)
{
    <CabecalhoPagina Titulo="Consulta" />
    <div class="alert alert-warning">Consulta não encontrada.</div>
    <a class="btn btn-outline-secondary" href="consultas">Voltar</a>
}
else
{
    <CabecalhoPagina Titulo="Consulta" Subtitulo="@(consulta.DataHora?.ToString("dd/MM/yyyy HH:mm"))">
        <a class="btn btn-outline-primary" href="consultas/editar/@consulta.Id">Editar</a>
        <a class="btn btn-outline-secondary" href="consultas">Voltar</a>
    </CabecalhoPagina>

    <div class="row g-4">
        <div class="col-lg-6">
            <Cartao Titulo="Paciente">
                <dl class="row mb-0">
                    <dt class="col-sm-4">Nome</dt>
                    <dd class="col-sm-8">@consulta.Paciente?.Nome</dd>
                    <dt class="col-sm-4">CPF</dt>
                    <dd class="col-sm-8">@consulta.Paciente?.Cpf</dd>
                    <dt class="col-sm-4">Telefone</dt>
                    <dd class="col-sm-8">@consulta.Paciente?.Telefone</dd>
                </dl>
            </Cartao>
        </div>
        <div class="col-lg-6">
            <Cartao Titulo="Médico">
                <dl class="row mb-0">
                    <dt class="col-sm-4">Nome</dt>
                    <dd class="col-sm-8">@consulta.Medico?.Nome</dd>
                    <dt class="col-sm-4">CRM</dt>
                    <dd class="col-sm-8">@consulta.Medico?.Crm</dd>
                    <dt class="col-sm-4">Especialidade</dt>
                    <dd class="col-sm-8">@consulta.Medico?.Especialidade</dd>
                </dl>
            </Cartao>
        </div>
        <div class="col-12">
            <Cartao Titulo="Observações">
                <p class="mb-0">@(string.IsNullOrWhiteSpace(consulta.Observacoes) ? "Sem observações." : consulta.Observacoes)</p>
            </Cartao>
        </div>
    </div>
}

@code {
    [Parameter]
    public int Id { get; set; }

    private Consulta? consulta;
    private bool carregando = true;

    protected override async Task OnInitializedAsync()
    {
        consulta = await Db.Consultas
            .Include(c => c.Paciente)
            .Include(c => c.Medico)
            .FirstOrDefaultAsync(c => c.Id == Id);
        carregando = false;
    }
}
```

**Teste:** na lista, clique em Detalhes. Teste também `/consultas/999`.

**Commit:**
```
git add -A
git commit -m "Adiciona tela de detalhes da consulta"
```

### Passo 6: Tela de editar consulta

Mesmo jeito do editar paciente: `FindAsync(Id)`, passa a consulta ao `FormConsulta` junto com as listas, e no salvar só `SaveChangesAsync()`, porque o EF Core já acompanha a consulta que veio do `Db`.

**Crie `Components/Pages/ConsultaEditar.razor`:**

```razor
@page "/consultas/editar/{Id:int}"
@inject AppDbContext Db
@inject NavigationManager Navegacao

<CabecalhoPagina Titulo="Editar consulta" />

@if (carregando)
{
    <p class="text-muted">Carregando...</p>
}
else if (consulta == null)
{
    <div class="alert alert-warning">Consulta não encontrada.</div>
    <a class="btn btn-outline-secondary" href="consultas">Voltar</a>
}
else
{
    <div class="row g-4">
        <div class="col-lg-6">
            <Cartao Titulo="Dados da consulta">
                <FormConsulta Consulta="consulta" Pacientes="pacientes" Medicos="medicos" OnSalvar="SalvarConsulta">
                    <a class="btn btn-outline-secondary ms-2" href="consultas">Cancelar</a>
                </FormConsulta>
            </Cartao>
        </div>
    </div>
}

@code {
    [Parameter]
    public int Id { get; set; }

    private Consulta? consulta;
    private List<Paciente> pacientes = new();
    private List<Medico> medicos = new();
    private bool carregando = true;

    protected override async Task OnInitializedAsync()
    {
        pacientes = await Db.Pacientes.OrderBy(p => p.Nome).ToListAsync();
        medicos = await Db.Medicos.OrderBy(m => m.Nome).ToListAsync();
        consulta = await Db.Consultas.FindAsync(Id);
        carregando = false;
    }

    private async Task SalvarConsulta(Consulta consultaEditada)
    {
        await Db.SaveChangesAsync();
        Navegacao.NavigateTo("consultas");
    }
}
```

**Teste:** clique em Editar, troque o médico ou as observações e salve. A lista mostra o novo nome.

**Commit:**
```
git add -A
git commit -m "Adiciona tela de edicao de consulta"
```

Ao terminar: marque os seus itens no `README.md`, faça um commit "Atualiza tarefas da parte 2 no README", `git push` e abra o Pull Request.

## 6. Juntando tudo

1. Abra o PR, espere o grupo olhar e faça o merge na `main` pelo GitHub.
2. Se o GitHub disser que há conflito (quase sempre no `NavMenu.razor`), resolva mantendo **os dois** itens do menu.
3. Depois de cada merge, todos rodam `git checkout main && git pull`.
4. Teste final na `main`, com o banco vazio: cadastre, edite, exclua, reinicie o app e confira que os dados continuam.

## 7. Dados de exemplo para a apresentação

O professor pede que os dados sejam inseridos **durante** a apresentação, pelas telas. Ensaiem nesta ordem:

| Tela | Dados |
|---|---|
| Médicos | Ana Ribeiro, `12345/RO`, Cardiologia |
| Médicos | Carlos Mendes, `67890/RO`, Pediatria |
| Pacientes | Maria Souza, `123.456.789-00`, maria@exemplo.com, `(69) 99999-1234` |
| Pacientes | João Lima, `987.654.321-00`, joao@exemplo.com, `(69) 98888-4321` |
| Consultas | Maria com Ana, amanhã às 14:30, "Retorno" |
| Consultas | João com Carlos, amanhã às 9:00 |

Roteiro de demonstração: mostre um erro de validação (CPF `123`), cadastre, abra os detalhes de uma consulta, edite, tente excluir a Maria (aparece o aviso de que ela tem consulta), exclua a consulta e depois a Maria, reinicie o app e mostre que os dados continuam.

## 8. O que cada um explica

| Integrante | Trecho sugerido |
|---|---|
| 1 (base) | `AppDbContext` e as relações, `Program.cs` com a string de conexão, migration, `Pacientes.razor` + `FormPaciente` |
| 2 (parte 1) | `BotaoExcluir` (EventCallback), `ExcluirPaciente` (por que conferir as consultas antes), `PacienteEditar` (rota com parâmetro e `FindAsync`) |
| 3 (parte 2) | `FormConsulta` (`InputSelect` e `[Range]`), `Include` em `Consultas.razor`, `ConsultaDetalhes` |
