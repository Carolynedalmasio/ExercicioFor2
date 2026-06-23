using System.Xml.Serialization;

double SomaKwh = 0, mediaConsumo = 0, Acumulador = 0;

for (int mes = 1; mes <= 6; mes++)
{
    Console.WriteLine("Solicite o consumo em kWh");
    SomaKwh = int.Parse(Console.ReadLine());

    Acumulador = Acumulador + SomaKwh;

    mediaConsumo = Acumulador / 6;

    if(mediaConsumo > 300)
    {
        Console.WriteLine($"Alto Consumo");

    }
    else
    {
        Console.WriteLine($"Consumo Normal");
    }

 }