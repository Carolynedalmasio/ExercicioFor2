double Diametros = 0, media = 0;
int PD = 0;

for (int i = 1; i <= 10; i++)
{
    Console.WriteLine($"Digite o diâmetro da peça atual que você deseja: ");
    Diametros = Diametros + i;

    if(Diametros < 14.8 || Diametros > 15.2)
    {
        Diametros++;
    }
}
media = Diametros / 10;

Console.WriteLine($"Média {media}");
Console.WriteLine($"O total de peças é: {Diametros}");


    