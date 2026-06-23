double saldoInicial = 0;

Console.WriteLine("Digite o seu saldo inicial: ");
saldoInicial = double.Parse(Console.ReadLine());

for (int mes = 1;  mes <= 12; mes++)
{
    saldoInicial = saldoInicial * 1.006;
    Console.WriteLine($"O saldo do mês atual é: {saldoInicial}");
}