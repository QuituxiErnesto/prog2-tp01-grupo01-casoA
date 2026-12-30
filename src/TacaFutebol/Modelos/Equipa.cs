
public class Equipa
{
    private string nome;
    public string Nome
    {
        get { return nome; }
    }
    public int Pontos
    {
        get { return pontos; }
    }
    public int Marcados
    {
        get { return marcados; }
    }
    public int Sofridos
    {
        get { return sofridos; }
    }
    private int pontos;
    private int marcados;
    private int sofridos;
    private List<Jogador> jogadores=new List<Jogador>();
    public Equipa(string nome,int pontos,int marcados, int sofridos)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new NomeInvalidoException("Campo Obrigatorio");
        }
        this.nome=nome;
        this.pontos=pontos;
        this.marcados=marcados;
        this.sofridos=sofridos;
        
    }
    public void AdicionarMembro(Jogador jogador)
    {
        if(jogadores.Count >= 10)
        {
           throw new EquipaCompletaException("Maximo de \"10\" Membros!");
        }
        else
        {
            if (jogadores.Any(j=> j.Camisola==jogador.Camisola))
            {
                throw new JogadorDuplicadoException("Este jogador ja existe!");
            }
            else
            {
                jogadores.Add(jogador);
                Console.WriteLine($"{jogador} adicionado a equipa: {this.nome}");
            }
        }
    }
    public void RegistarResultados(int marcados, int sofridos)
    {
        this.marcados+=marcados;
        this.sofridos+=sofridos;
        if (marcados > sofridos)
        {
            pontos+=3;
        }
        else if(marcados == sofridos)
        {
            pontos+=1;
        }
        else
        {
            pontos+=0;
        }        
    }
        public void MostarEquipa()
    {
        Console.WriteLine($"======LISTA DE EQUIPA: {this.nome}.======");
        foreach(var jogador in jogadores)
        {
            Console.WriteLine(jogador);
        }
    }

}