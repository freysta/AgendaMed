using System.ComponentModel.DataAnnotations;
using AgendaMed.Components.Models;

var total = 0;
void Verificar(string campo, string valor, bool esperado)
{
    var paciente = new Paciente();
    var contexto = new ValidationContext(paciente) { MemberName = campo };
    var valido = Validator.TryValidateProperty(valor, contexto, new List<ValidationResult>());
    if (valido != esperado)
        throw new Exception($"Validação incorreta para {campo}: '{valor}'. Esperado: {esperado}.");
    total++;
}

foreach (var cpf in new[] { "529.982.247-25", "52998224725", "111.444.777-35", "012.345.678-90" })
    Verificar(nameof(Paciente.Cpf), cpf, true);

foreach (var cpf in new[] { "", "123", "5299822472", "529982247250", "529.982.247-15", "529.982.247-24", "529.982.247-25\n", "abc52998224725", "５２９９８２２４７２５" })
    Verificar(nameof(Paciente.Cpf), cpf, false);

for (var digito = '0'; digito <= '9'; digito++)
    Verificar(nameof(Paciente.Cpf), new string(digito, 11), false);

foreach (var telefone in new[] { "(11) 3333-4444", "(11) 98765-4321" })
    Verificar(nameof(Paciente.Telefone), telefone, true);

foreach (var telefone in new[] { "", "(11) 333-4444", "(11) 98765-43210", "(1) 3333-4444", "(11) abcd-4444", "(11) 98765-4321\n" })
    Verificar(nameof(Paciente.Telefone), telefone, false);

Console.WriteLine($"{total} casos de validação passaram.");
