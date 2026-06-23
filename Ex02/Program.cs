double SaldoInicial = 0;

Console.WriteLine("Digite o seu saldo inicial: ");
SaldoInicial = double.Parse(Console.ReadLine());

for (int mes = 1;  mes <= 12; mes++)
{
    SaldoInicial = SaldoInicial * 1.006;
    Console.WriteLine($"O saldo do mês atual é: {SaldoInicial}");
}