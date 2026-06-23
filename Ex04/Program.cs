int totaVendas, FatuTotal = 0, maiorVenda = 0, Valor;

Console.WriteLine("Digite a quantidade total de vendas: ");
totaVendas = int.Parse(Console.ReadLine());

for (int i = 0; i < totaVendas; i++)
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

