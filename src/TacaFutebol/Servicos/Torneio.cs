public class Torneio
{
    List<Equipa> equipas = new List<Equipa>();
    List<Equipa> equipasClassificacao = new List<Equipa>();
    List<Arbitro> arbitros = new List<Arbitro>();
    List<Pessoa> pessoas = new List<Pessoa>();
    List<Jogo> jogos = new List<Jogo>();
    public List<Equipa> OrdemClassificacao()
    {
        equipasClassificacao= equipas.OrderByDescending(e => e.Pontos)
        .ThenByDescending(e => e.Marcados)
        .ToList();
        return equipasClassificacao;
    }
    public List<Pessoa> ListaDePessoa()
    {
        return pessoas;
    }

    public void AdicionarEquipa(Equipa equipa)
    {
        equipas.Add(equipa);
    }
        public void InscreverJogador(Jogador jogador, Equipa equipa)
    {
        equipa.AdicionarMembro(jogador);
        pessoas.Add(jogador);
    }
    public void RegistarArbitro(Arbitro arbitro)
    {
        arbitros.Add(arbitro);
        pessoas.Add(arbitro);
    }
    public Equipa ProcurarEquipa(string nome)
    {
        foreach (Equipa equipa in equipas)
        {
            if (equipa.Nome == nome)
            {
                return equipa;
            }
        }
        throw new EquipaInvalidaException($"Equipa {nome} nao encontrada");
    }
    public Arbitro ProcurarArbitro(string nome)
    {
        foreach (Arbitro arbitro in arbitros)
        {
            if (arbitro.Nome == nome)
            {
                return arbitro;
            }
        }
        throw new ArbitroInvalidoException($"Arbitro {nome} nao encontrada");;
    }
    public void RegistarJogo(Jogo jogo)
    {
        jogos.Add(jogo);
    }
    public void MostrarTabela()
    {
        foreach (Equipa equipa in equipas)
        {
            Console.WriteLine($"{equipa.Nome} - Pontos: {equipa.Pontos} Marcados: {equipa.Marcados} Sofridos: {equipa.Sofridos}");
        }
    }
}