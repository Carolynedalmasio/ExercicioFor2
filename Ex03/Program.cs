double maiorTemp, menorTemp, Tempe;
 Console.WriteLine("Digite é a temperatura:");
Tempe = double.Parse(Console.ReadLine());
maiorTemp = Tempe;
menorTemp = Tempe;

for (int i = 2; i <= 8; i++)
{
    Console.WriteLine($"Digite a temperatura {Tempe}:");

    if (Tempe > maiorTemp)
    {
        maiorTemp = Tempe;
    }

    if (Tempe < menorTemp)
    {
        menorTemp = Tempe;
    }

}
Console.WriteLine($"Número {maiorTemp}");
Console.WriteLine($"Número {menorTemp}");
