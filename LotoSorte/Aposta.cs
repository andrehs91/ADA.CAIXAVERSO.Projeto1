namespace LotoSorte;

internal class Aposta
{
    public List<int> Numeros { get; private set; }

    public Aposta()
    {
        Numeros = [];
    }

    public void AdicionarNumero(int numero)
    {
        if (numero < 1 || numero > 60)
        {
            Console.WriteLine("\nATENÇÃO: O número deve estar entre 1 e 60.\n");
            return;
        }

        if (Numeros.Contains(numero))
        {
            Console.WriteLine($"\nATENÇÃO: O número {numero} já foi informado.\n");
            return;
        }

        Numeros.Add(numero);
    }
}
