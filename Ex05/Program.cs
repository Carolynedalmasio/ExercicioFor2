int votoSIM = 0, votoNAO = 0, Abstencoes = 0;

for (int i = 1; i <= 15; i++)
{
    Console.WriteLine("1- Sim --");
    Console.WriteLine("2- Não --");
    Console.WriteLine("3- Abstenção-;");
    Console.WriteLine("Selecione: ");
    int opcao = int.Parse(Console.ReadLine());

    switch (opcao)
    {

        case 1:
            votoSIM++;
            break;

        case 2:
            votoNAO++;
            break;
        case 3:
            Abstencoes++;
            break;



    }
}

if (votoSIM >= 8)
{
    Console.WriteLine("O seu projeto foi aprovado!");
}
else
{
    Console.WriteLine("O seu projeto foi rejeitado!");
}

Console.WriteLine($"Total de votos para Sim: {votoSIM}. Total de votos para Não: {votoNAO}. Total de votos para Abstenção: " +
    $"{Abstencoes}.");