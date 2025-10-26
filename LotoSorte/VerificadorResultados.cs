namespace LotoSorte;

internal class VerificadorResultados
{
    private int QuantidadeAcertos = 0;

    public int ContarAcertos(Concurso concurso, Aposta aposta)
    {
        foreach (var numero in aposta.Numeros)
        {
            if (concurso.NumerosSorteados.Contains(numero))
            {
                QuantidadeAcertos++;
            }
        }
        return QuantidadeAcertos;
    }

    public string MensagemResultado()
    {
        return QuantidadeAcertos switch
        {
            6 => "Parabéns! Você acertou a Sena.",
            5 => "Parabéns! Você acertou a Quina.",
            4 => "Parabéns! Você acertou a Quadra.",
            _ => "Que pena. Não foi dessa vez.",
        };
    }
}
