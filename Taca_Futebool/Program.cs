

var e1=new Equipa("Real Madrid", 0, 0, 0);
//var j1=new Jogador("Cristiano Ronaldo", 36, "Avançado");
//e1.AdicionarMembro(j1);

public class Equipa
{
    public string Nome{get;}
    public int Pontos{get; private set;}
    public int Marcados{get; private set;}
    public int Sofridos{get; private set;}
    //public List<Jogador> Jogadores{get;} = new List<Jogador>();
    public Equipa(string name, int pontos, int marcados, int sofridos)
    {
        this.Nome = name;
        this.Pontos = pontos;
        this.Marcados = marcados;
        this.Sofridos = sofridos;
    }
    //public void AdicionarMembro(Jogadores jogador)
    //{
    //    Jogadores.Add(jogador);
    //}
    //public void ObterJogadores()
    //{
    //    foreach(var jogador in Jogadores)
    //    {
    //        Console.WriteLine($"Nome: {jogador.Nome}, Idade: {jogador.Idade}, Posicao: {jogador.Posicao}");
    //    }
    //}
    public void RegistarResultado(int marcados, int sofridos)
    {
        this.Marcados += marcados;
        this.Sofridos += sofridos;
        if(marcados > sofridos)
        {
            this.Pontos += 3;
        }
        else if(marcados == sofridos)
        {
           this.Pontos += 1;
        }
    }
    
}