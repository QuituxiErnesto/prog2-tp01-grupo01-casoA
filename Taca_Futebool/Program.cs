

var e1=new Equipa("Real Madrid", 0, 0, 0);
//var j1=new Jogador("Cristiano Ronaldo", 36, "Avançado");
//e1.AdicionarMembro(j1);

public class Equipa
{
    private string nome;
    private int pontos;
    private int marcados;
    private int sofridos;
//    private List<jogador> jogadores=new List<jogador>();
    public Equipa(string nome,int pontos,int marcados, int sofridos)
    {
        this.nome=nome;
        this.pontos=pontos;
        this.marcados=marcados;
        this.sofridos=sofridos;
    }
/*    public void AdicionarMembro(jogador membro)
    {
        jogadores.Add(membro);
    }*/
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
}