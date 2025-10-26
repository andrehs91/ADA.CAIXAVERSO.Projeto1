namespace LotoSorte;

internal class Concurso
{
    public List<int> NumerosSorteados { get; private set; }

    public Concurso()
    {
        NumerosSorteados = SortearNumeros();
    }

    private static List<int> SortearNumeros()
    {
        Random random = new();
        List<int> numerosSorteados = [];
        while (numerosSorteados.Count < 6)
        {
            int numeroSorteado = random.Next(1, 61);
            if (!numerosSorteados.Contains(numeroSorteado))
            {
                numerosSorteados.Add(numeroSorteado);
            }
        }
        ;
        return numerosSorteados;
    }
}
