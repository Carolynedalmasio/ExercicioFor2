double diametros = 0, media = 0;
int PD = 0;

for (int i = 1; i <= 10; i++)
{
    Console.WriteLine($"Digite o diâmetro da peça atual que você deseja: ");
    diametros = diametros + i;

    if(diametros < 14.8 || diametros > 15.2)
    {
        diametros++;
    }
}
media = diametros / 10;

Console.WriteLine($"Média {media}");
Console.WriteLine($"O total de peças é: {diametros}");


    