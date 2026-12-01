# Proposta – Trabalho Final de Blazor

**Integrantes:**
1. _(nome)_
2. _(nome)_
3. _(nome)_

**Nome do sistema:** AgendaMed

**Problema e usuário:** Em clínicas pequenas, a recepção marca consultas em caderno ou planilha, o que gera horários repetidos e dados de pacientes espalhados. O AgendaMed é usado pela recepcionista da clínica para cadastrar pacientes e médicos e marcar, consultar, remarcar e cancelar consultas em um só lugar.

**Entidades e relações (3 tabelas):**
- **Paciente** (nome, CPF, e-mail, telefone)
- **Médico** (nome, CRM, especialidade)
- **Consulta** (data e hora, observações), que liga as duas:
  - um **Paciente** tem várias **Consultas**;
  - um **Médico** tem várias **Consultas**;
  - cada **Consulta** pertence a um Paciente e a um Médico.

**Telas previstas:**
1. Início: nome, finalidade e quantidade de pacientes, médicos e consultas.
2. Pacientes: cadastro e listagem, com editar e excluir (CRUD completo).
3. Médicos: cadastro e listagem, com editar e excluir (CRUD completo).
4. Consultas: cadastro e listagem mostrando o nome do paciente e do médico, com editar e excluir.
5. Detalhes da consulta (`/consultas/{id}`): dados de uma única consulta.
