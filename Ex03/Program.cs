double MaiorTemp, MenorTemp, Tempe;
 Console.WriteLine("Digite é a temperatura:");
Tempe = double.Parse(Console.ReadLine());
MaiorTemp = Tempe;
MenorTemp = Tempe;

for (int i = 2; i <= 8; i++)
{
    Console.WriteLine($"Digite a temperatura {Tempe}:");

    if (Tempe > MaiorTemp)
    {
        MaiorTemp = Tempe;
    }

    if (Tempe < MenorTemp)
    {
        MenorTemp = Tempe;
    }

}
Console.WriteLine($"Número {MaiorTemp}");
Console.WriteLine($"Número {MenorTemp}");
