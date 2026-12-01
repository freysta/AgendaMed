using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace AgendaMed.Components.Models.Validations;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public sealed class CpfValidoAttribute : ValidationAttribute
{
    public CpfValidoAttribute() : base("Informe um CPF válido, com 11 números e dígitos verificadores corretos.") { }

    public override bool IsValid(object? value)
    {
        // A obrigatoriedade é tratada pelo atributo Required.
        if (value is null || value is string { Length: 0 }) return true;
        if (value is not string cpf || !Regex.IsMatch(cpf, @"\A(?:[0-9]{11}|[0-9]{3}\.[0-9]{3}\.[0-9]{3}-[0-9]{2})\z"))
            return false;

        var numeros = cpf.Replace(".", "").Replace("-", "");
        if (numeros.All(numero => numero == numeros[0])) return false;

        // O primeiro verificador usa pesos 10..2; o segundo usa 11..2.
        for (var tamanho = 9; tamanho <= 10; tamanho++)
        {
            var soma = 0;
            for (var i = 0; i < tamanho; i++)
                soma += (numeros[i] - '0') * (tamanho + 1 - i);

            var resto = soma % 11;
            var digito = resto < 2 ? 0 : 11 - resto;
            if (numeros[tamanho] - '0' != digito) return false;
        }

        return true;
    }
}
