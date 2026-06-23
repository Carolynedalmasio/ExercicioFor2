double Preco = 0, totaBruto = 0, Desconto = 0, totaDesconto = 0;

for (int i = 1; i <= 10; i++)
{
    Console.WriteLine("Digite o peço do produto: ");
    Preco = double.Parse(Console.ReadLine());

    totaBruto = totaBruto + Preco;

    if (Preco >= 100.00)
    {
        Desconto = p=Preco * 0.10;
        totaDesconto = totaDesconto + Desconto;
    }
    else
    {
        Desconto = Preco * 0.05;
        totaDesconto = totaDesconto + Desconto;
    }
}


double total = totaBruto - totaDesconto;

Console.WriteLine($"O valor do desconto é de R${total}");