# Padrão visual do AgendaMed

Todas as telas usam **Bootstrap 5** (já vem no projeto) e as regras abaixo. Não crie CSS novo nem cores novas: se faltar algo, combine com o grupo e adicione em `wwwroot/app.css`.

## Cores

Definidas uma vez no começo de `wwwroot/app.css`:

| Variável | Cor | Onde |
|---|---|---|
| `--am-primaria` | `#0f766e` verde-azulado | botão principal, links, números de resumo |
| `--am-primaria-escura` | `#115e59` | hover dos botões, menu lateral |
| `--am-fundo` | `#f4f7f7` | fundo das páginas |

Para o resto, use as cores do Bootstrap pelo significado: `danger` para excluir e erros, `success` para confirmação, `secondary` para ações neutras.

## Estrutura de toda página

1. **`<CabecalhoPagina>`** no topo, com título, subtítulo de uma linha e, se tiver, os botões da página. Ele já coloca o `<PageTitle>`, então não escreva outro.
2. Mensagem de sucesso (`alert alert-success`), se a página salvou algo.
3. Conteúdo dentro de **`<Cartao>`**, em `row g-4`.
   - Cadastro + lista na mesma tela: formulário em `col-lg-4`, lista em `col-lg-8`.
   - Formulário sozinho (ex.: editar): `col-lg-6`.

## Botões

| Ação | Classe | Texto |
|---|---|---|
| Salvar / principal | `btn btn-primary` | verbo + coisa: "Salvar paciente" |
| Cancelar / voltar | `btn btn-outline-secondary` | "Cancelar", "Voltar" |
| Editar (na tabela) | `btn btn-sm btn-outline-primary` | "Editar" |
| Ver detalhes (na tabela) | `btn btn-sm btn-outline-secondary` | "Detalhes" |
| Excluir (na tabela) | `btn btn-sm btn-outline-danger` | "Excluir" |

Só **um** `btn-primary` por área. Excluir sempre pede confirmação.

## Formulários

- `EditForm` + `DataAnnotationsValidator`, um campo por `div class="mb-3"`.
- `label class="form-label"` com `for` igual ao `id` do campo. Ids no formato `form-<entidade>-<campo>`, ex.: `form-med-crm`.
- Campos: `form-control`; listas de escolha (`InputSelect`): `form-select`.
- Logo abaixo de cada campo: `<ValidationMessage For="..." class="text-danger" />`.
- Campo com formato fixo ganha `placeholder` mostrando o formato.
- Mensagens de validação ficam no model, em português, dizendo o que fazer: "Informe o CRM.", "Use o formato 123456/RO.".

## Tabelas

- Ficam dentro de um `Cartao`, envolvidas por `div class="table-responsive"`.
- Classe: `table table-hover align-middle mb-0`.
- Mostre o **nome** do registro relacionado, nunca o Id.
- Coluna de ações por último, alinhada à direita: `<td class="text-end">`.
- Datas: `@c.DataHora?.ToString("dd/MM/yyyy HH:mm")`.
- Lista vazia: `<p class="text-muted text-center py-4 mb-0">Nenhum médico cadastrado.</p>`.

## Modelo: tela de cadastro + lista

Copie de `Components/Pages/Pacientes.razor`. O esqueleto é:

```razor
@page "/medicos"
@inject IDbContextFactory<AppDbContext> DbFactory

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
```

## Modelo: linha da tabela com ações

```razor
<td class="text-end">
    <a class="btn btn-sm btn-outline-secondary" href="consultas/@c.Id">Detalhes</a>
    <a class="btn btn-sm btn-outline-primary" href="consultas/editar/@c.Id">Editar</a>
    <button type="button" class="btn btn-sm btn-outline-danger" @onclick="() => OnExcluir.InvokeAsync(c)">Excluir</button>
</td>
```

## Modelo: página de detalhes

```razor
<CabecalhoPagina Titulo="Consulta" Subtitulo="@(consulta.DataHora?.ToString("dd/MM/yyyy HH:mm"))">
    <a class="btn btn-outline-secondary" href="consultas">Voltar</a>
</CabecalhoPagina>

<div class="row g-4">
    <div class="col-lg-6">
        <Cartao Titulo="Dados da consulta">
            <dl class="row mb-0">
                <dt class="col-sm-4">Paciente</dt>
                <dd class="col-sm-8">@consulta.Paciente?.Nome</dd>
                <dt class="col-sm-4">Médico</dt>
                <dd class="col-sm-8">@consulta.Medico?.Nome</dd>
            </dl>
        </Cartao>
    </div>
</div>
```

## Menu lateral

Cada tela nova ganha um item em `Components/Layout/NavMenu.razor`, copiando o bloco de "Pacientes". Use o nome no plural: "Médicos", "Consultas".
