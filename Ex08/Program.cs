for (int i = 1; i <= 8; i++)
{
    string nome;
    Console.WriteLine("Digite o seu nome:");
    nome = Console.ReadLine();

    int QuanEstoque = 0;
    Console.WriteLine("Digite a quantidade de produtos que tem no estoque");
    QuanEstoque = int.Parse(Console.ReadLine());

    if(QuanEstoque < 5)
    {
        Console.WriteLine($"ATENÇÃO: O produto {nome} está com estoque crítico!");
    }

}
