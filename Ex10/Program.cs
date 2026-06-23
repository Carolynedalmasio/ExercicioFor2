double totaReembolsado = 0.0, totaDoBolso = 0.0, valorIntegra = 0;
int gasto = 0;

for(int i = 1; i <= 5; i++)
{
    Console.WriteLine("Digite o seu gasto consultor atual:");
    gasto = int.Parse(Console.ReadLine());

    if (gasto <= 150.0)
    {
        valorIntegra = valorIntegra + totaReembolsado;

    }
    else if(gasto > 150.0)
    {
        totaReembolsado = totaReembolsado + 150.0;
        totaDoBolso = gasto - 150.0;

    }
}

Console.WriteLine($"O total pago pela empresa é de R${totaReembolsado}.  A soma dos gastos excedentes que não" +
        $" serão reembolsados é de R${totaDoBolso}");