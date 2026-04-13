
bool continuar = true; //Variavel de Controle

while (continuar)
{
    //TITULO
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("###############################");
    Console.WriteLine("#     Conversor de Moedas     #");
    Console.WriteLine("###############################");
    Console.ResetColor();

    //COLETA DE DADOS
    Console.WriteLine("Escolha a moeda Destino");
    Console.WriteLine("1 - Dolar (USD)");
    Console.WriteLine("2 - Euro (EUR)");
    Console.WriteLine("3 - Libra (GBP)");
    Console.Write("\nOpcao: ");
    int opcao = int.Parse(Console.ReadLine());

    //OPCAO INVALIDA
    if (opcao < 1 ||opcao > 3)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Opção Invalida! Tente Novamente.");
        Console.ResetColor();
        Thread.Sleep(2000);
        continue;
    }
   

    Console.WriteLine(" Digite o valor em Reais (R$)");
    double valor_real = double.Parse(Console.ReadLine());

    Console.WriteLine("Qual o valor da Cotação atual: ");
    double cotacao = Double.Parse(Console.ReadLine());

    Double valor_convertido = valor_real / cotacao;

    Console.WriteLine("\n----------------------------");
    Console.ForegroundColor = ConsoleColor.Yellow;

    //SWITCH

    switch (opcao)
    {
        case 1:
            Console.WriteLine($"Resultado: US$ {valor_convertido:N2}");
            break;

        case 2:
            Console.WriteLine($"Resultado: € {valor_convertido:N2}");
            break;

        case 3:
            Console.WriteLine($"Resultado: £ {valor_convertido:N2}");
            break;

        default:
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Opção Inválida");
            break;
    }

    Console.ResetColor();
    Console.WriteLine("-------------------------------------");
    Console.WriteLine("\n Pressione qualquer tecla para uma nova conversão");
    Console.ReadKey();
}