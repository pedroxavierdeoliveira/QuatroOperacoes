ConsoleKey opcao;
do
{
    Console.Clear();
    Console.WriteLine("------ Quatro operações ------");

    Console.WriteLine("\n------ Selecione uma opção do menu ------");
    Console.WriteLine("1 - Soma");
    Console.WriteLine("2 - Subtração");
    Console.WriteLine("3 - Multiplicação");
    Console.WriteLine("4 - Divisão");
    Console.WriteLine("0 - Sair");

    opcao = Console.ReadKey(true).Key;

    Console.Clear();

    if (opcao == ConsoleKey.D1 || opcao == ConsoleKey.NumPad1)
    {
        double n1, n2, resultado;

        Console.Write("Digite o primeiro número: ");
        n1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Digite o segundo número: ");
        n2 = Convert.ToDouble(Console.ReadLine());

        resultado = n1 + n2;
        Console.WriteLine($"{n1} + {n2} = {resultado:N2}");
    }
    else if (opcao == ConsoleKey.D2 || opcao == ConsoleKey.NumPad2)
    {
        double n1, n2, resultado;

        Console.Write("Digite o primeiro número: ");
        n1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Digite o segundo número: ");
        n2 = Convert.ToDouble(Console.ReadLine());

        resultado = n1 - n2;
        Console.WriteLine($"{n1} - {n2} = {resultado:N2}");
    }
    else if (opcao == ConsoleKey.D3 || opcao == ConsoleKey.NumPad3)
    {
        double n1, n2, resultado;

        Console.Write("Digite o primeiro número: ");
        n1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Digite o segundo número: ");
        n2 = Convert.ToDouble(Console.ReadLine());

        resultado = n1 * n2;
        Console.WriteLine($"{n1} x {n2} = {resultado:N2}");
    }
    else if (opcao == ConsoleKey.D4 || opcao == ConsoleKey.NumPad4)
    {
        double n1, n2, resultado;

        Console.Write("Digite o primeiro número: ");
        n1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Digite o segundo número: ");
        n2 = Convert.ToDouble(Console.ReadLine());

        if (n2 == 0)
        {
            Console.WriteLine("O divisor não pode ser zero!");
        }
        else
        {
            resultado = n1 / n2;
            Console.WriteLine($"{n1} ÷ {n2} = {resultado:N2}");
        }
    }
    else if (opcao == ConsoleKey.D0 || opcao == ConsoleKey.NumPad0)
    {
        Console.WriteLine("\n\n------ Obrigado por utilizar o programa! ------");
    }
    else
    {
        Console.WriteLine("Favor digitar uma opção válida!");
    }
    
    Console.WriteLine("\nPressione uma tecla para continuar...");
    Console.ReadKey();
}
while (opcao != ConsoleKey.D0 && opcao != ConsoleKey.NumPad0);