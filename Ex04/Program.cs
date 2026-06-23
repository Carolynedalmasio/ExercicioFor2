int totalVendas, FatuTotal = 0, maiorVenda = 0, Valor;

Console.WriteLine("Digite a quantidade total de vendas: ");
totalVendas = int.Parse(Console.ReadLine());

for (int i = 0; i < totalVendas; i++)
{
    Console.WriteLine("Digite o valor total de vendas: ");
    Valor = int.Parse(Console.ReadLine());

    FatuTotal = FatuTotal + maiorVenda;

    if (Valor > maiorVenda)
    {
        maiorVenda = Valor;
    }
}
Console.WriteLine($"Faturamento total: {FatuTotal}. Valor da maior temperatura {maiorVenda}");

