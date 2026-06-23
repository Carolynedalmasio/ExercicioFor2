int alunosMenores30 = 0;

for(int i = 1; i <= 12; i++)
{
    Console.WriteLine("Digite a idade atual do aluno:");
    alunosMenores30 = int.Parse(Console.ReadLine());

    if (alunosMenores30 < 30)
    
        alunosMenores30++;
}

double porcentagem = (alunosMenores30 / 12.0) * 100;
Console.WriteLine($"O porcentual final é: {porcentagem}");