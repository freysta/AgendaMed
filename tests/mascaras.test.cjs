const { test } = require('node:test');
const assert = require('node:assert/strict');
const { readFileSync } = require('node:fs');
const { join } = require('node:path');
const vm = require('node:vm');

let aoDigitar;
vm.runInNewContext(readFileSync(join(__dirname, '../AgendaMed/wwwroot/mascaras.js'), 'utf8'), {
    document: { addEventListener: (_, callback) => { aoDigitar = callback; } },
    Event,
});

function preencher(tipo, valor, cursor = valor.length) {
    const eventos = [];
    const campo = {
        value: valor,
        selectionStart: cursor,
        dataset: { mascara: tipo },
        matches: () => true,
        setSelectionRange(inicio) { this.selectionStart = inicio; },
        dispatchEvent(evento) { eventos.push([evento.type, this.value]); },
    };
    aoDigitar({ target: campo });
    assert.deepEqual(eventos, [['change', campo.value]]);
    return campo;
}

test('CPF ganha pontuação durante a digitação', () => {
    let valor = '';
    for (const numero of '12345678901') valor = preencher('cpf', valor + numero).value;
    assert.equal(valor, '123.456.789-01');
    assert.equal(preencher('cpf', '1234').value, '123.4');
});

test('telefone aceita DDD, fixo e celular', () => {
    assert.equal(preencher('telefone', '11').value, '(11');
    assert.equal(preencher('telefone', '1133334444').value, '(11) 3333-4444');
    let valor = '';
    for (const numero of '11987654321') valor = preencher('telefone', valor + numero).value;
    assert.equal(valor, '(11) 98765-4321');
});

test('colar valores formatados ou com outros caracteres preserva somente os números', () => {
    assert.equal(preencher('cpf', '123.456.789-01').value, '123.456.789-01');
    assert.equal(preencher('telefone', '(11) 98765-4321').value, '(11) 98765-4321');
    assert.equal(preencher('cpf', 'abc12345678901999').value, '123.456.789-01999');
});

test('números excedentes não são cortados silenciosamente antes da validação', () => {
    assert.equal(preencher('telefone', '119876543210').value, '(11) 98765-43210');
    assert.equal(preencher('cpf', '529982247250').value, '529.982.247-250');
});

test('apagar tudo deixa o campo vazio', () => {
    assert.equal(preencher('cpf', '').value, '');
    assert.equal(preencher('telefone', '(').value, '');
});

test('edição no meio mantém o cursor junto ao dígito editado', () => {
    const campo = preencher('cpf', '123.956.789-01', 5);
    assert.equal(campo.value, '123.956.789-01');
    assert.equal(campo.selectionStart, 5);
    const apagado = preencher('cpf', '123456.789-01', 3);
    assert.equal(apagado.value, '123.456.789-01');
    assert.equal(apagado.selectionStart, 3);
});
