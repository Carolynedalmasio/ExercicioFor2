int AlunosMenores30 = 0;

for(int i = 1; i <= 12; i++)
{
    Console.WriteLine("Digite a idade atual do aluno:");
    AlunosMenores30 = int.Parse(Console.ReadLine());

    if (AlunosMenores30 < 30)
    
        AlunosMenores30++;
}

double porcentagem = (AlunosMenores30 / 12.0) * 100;
Console.WriteLine($"O porcentual final é: {porcentagem}");