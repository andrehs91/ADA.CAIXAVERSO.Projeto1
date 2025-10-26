namespace LotoSorte;

internal class InterfaceUsuario
{
    public static void Executar()
    {
        bool sair = false;
        while (!sair)
        {
            ExibirMenu();
            int opcao = LerIntValido();

            switch (opcao)
            {
                case 1:
                    Jogar();
                    break;
                case 2:
                    sair = true;
                    Console.WriteLine("\nObrigado por jogar.");
                    break;
                default:
                    Console.WriteLine("\nOpção inválida!");
                    break;
            }

            if (!sair)
            {
                Console.WriteLine("\nPressione qualquer tecla para continuar.");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }

    private static void ExibirMenu()
    {
        string cabecalho = "\n##### LotoSorte ";
        cabecalho = cabecalho.PadRight(30, '#');
        Console.WriteLine(cabecalho);
        Console.WriteLine("Escolha uma opção:");
        Console.WriteLine($"1 - Fazer Aposta");
        Console.WriteLine($"2 - Sair");
        Console.Write("\n> ");
    }

    private static int LerIntValido()
    {
        string? entrada = Console.ReadLine();
        while (true)
        {
            if (!string.IsNullOrWhiteSpace(entrada) && int.TryParse(entrada, out int resultado) && resultado > 0)
            {
                return resultado;
            }

            Console.Write("Valor inválido. Digite um número inteiro maior que 0: ");
            entrada = Console.ReadLine();
        }
    }

    private static void Jogar()
    {
        Aposta aposta = new();
        Console.WriteLine("\nVocê irá escolher 6 números.");
        while (aposta.Numeros.Count < 6)
        {
            Console.Write($"Digite o {Ordinal(aposta.Numeros.Count)} número: ");
            aposta.AdicionarNumero(LerIntValido());
        }

        Concurso concurso = new();

        Console.WriteLine($"\nNúmeros apostados: {string.Join(", ", aposta.Numeros)}");
        Console.WriteLine($"Números sorteados: {string.Join(", ", concurso.NumerosSorteados)}");

        VerificadorResultados verificadorResultados = new();
        int quantidadeAcertos = verificadorResultados.ContarAcertos(concurso, aposta);
        Console.WriteLine($"Quantidade de acertos: {quantidadeAcertos}");
        Console.WriteLine(verificadorResultados.MensagemResultado());
    }

    private static string Ordinal(int quantidade)
    {
        return quantidade switch
        {
            0 => "primeiro",
            1 => "segundo",
            2 => "terceiro",
            3 => "quarto",
            4 => "quinto",
            5 => "sexto",
            _ => "ERRO",
        };
    }
}
