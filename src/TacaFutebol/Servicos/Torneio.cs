public class Torneio
{
    List<Equipa> equipas = new List<Equipa>();
    List<Equipa> equipasClassificacao = new List<Equipa>();
    List<Pessoa> pessoas = new List<Pessoa>();
    List<Jogo> jogos = new List<Jogo>();

    public void AdicionarEquipa(Equipa equipa)
    {
        equipas.Add(equipa);
    }
}