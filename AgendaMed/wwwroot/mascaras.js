(() => {
    function formatar(numeros, tipo) {
        if (tipo === "cpf") {
            return numeros.replace(/^(\d{3})(\d)/, "$1.$2")
                .replace(/^(\d{3}\.\d{3})(\d)/, "$1.$2")
                .replace(/^(\d{3}\.\d{3}\.\d{3})(\d)/, "$1-$2");
        }

        if (!numeros) return "";
        if (numeros.length <= 2) return `(${numeros}`;
        const ddd = numeros.slice(0, 2);
        const telefone = numeros.slice(2);
        const prefixo = numeros.length >= 11 ? 5 : 4;
        const local = telefone.length > prefixo
            ? `${telefone.slice(0, prefixo)}-${telefone.slice(prefixo)}`
            : telefone;
        return `(${ddd}) ${local}`;
    }

    // Delegação atende também formulários inseridos ao navegar ou reiniciar o cadastro.
    document.addEventListener("input", (evento) => {
        const campo = evento.target;
        if (!campo.matches?.('input[data-mascara="cpf"], input[data-mascara="telefone"]')) return;
        if (evento.isComposing) return;

        const original = campo.value;
        const cursor = campo.selectionStart ?? original.length;
        const digitosAntes = original.slice(0, cursor).replace(/\D/g, "").length;
        // Preserva números excedentes para a validação rejeitar, sem mudar o dado informado.
        const numeros = original.replace(/\D/g, "");
        const formatado = formatar(numeros, campo.dataset.mascara);
        campo.value = formatado;

        // Mantém o cursor junto ao número editado, inclusive ao colar ou apagar no meio.
        let posicao = 0;
        let contagem = 0;
        while (posicao < formatado.length && contagem < digitosAntes) {
            if (/\d/.test(formatado[posicao])) contagem++;
            posicao++;
        }
        campo.setSelectionRange(posicao, posicao);

        // InputText usa onchange: envia o valor formatado ao modelo a cada entrada.
        campo.dispatchEvent(new Event("change", { bubbles: true }));
    }, true);
})();
