using System.Xml.Serialization;

double somaKwh = 0, mediaconsumo = 0, acumulador = 0;

for (int mes = 1; mes <= 6; mes++)
{
    Console.WriteLine("Solicite o consumo em kWh");
    somaKwh = int.Parse(Console.ReadLine());

    acumulador = acumulador + somaKwh;

    mediaconsumo = acumulador / 6;

    if(mediaconsumo > 300)
    {
        Console.WriteLine($"Alto Consumo");

    }
    else
    {
        Console.WriteLine($"Consumo Normal");
    }

 }