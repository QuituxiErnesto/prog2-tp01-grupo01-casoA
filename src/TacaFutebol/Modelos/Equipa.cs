
public class Equipa
{
    private string nome;
    private int pontos;
    private int marcados;
    private int sofridos;
    private List<Jogador> jogadores=new List<Jogador>();
    public Equipa(string nome,int pontos,int marcados, int sofridos)
    {
        this.nome=nome;
        this.pontos=pontos;
        this.marcados=marcados;
        this.sofridos=sofridos;
    }
    public void AdicionarMembro(Jogador jogador)
    {
        if (jogadores.Contains(jogador))
        {
            throw new CompeticaoException("Este jogador ja existe!");
        }else
        {
            jogadores.Add(jogador);
            Console.WriteLine($" Adicionado");
        }
    }
    public void RegistarResultados(int marcados, int sofridos)
    {
        marcados+=marcados;
        sofridos-=sofridos;
        if (marcados > sofridos)
        {
            pontos+=3;
        }else if(marcados == sofridos)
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
        foreach(var jogador in jogadores)
        {
            Console.WriteLine(jogador);
        }
    }

}