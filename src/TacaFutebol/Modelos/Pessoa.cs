
public class Pessoa
{
    private string nome;
    private int idade;

        public Pessoa(string nome, int idade)
    {
        this.nome = nome;
        this.idade = idade;
    }

    public virtual string Funcao()
    {
        return "Pessoa";
    }
    public override string ToString()
    {
        return $"{this.Funcao()} — {this.nome}, {this.idade} anos";
    }
}
public class Jogador : Pessoa
{
    private int camisola;
    private string posicao;

    public Jogador(string nome, int idade, int camisola, string posicao) : base(nome, idade)
    { 
        if (camisola < 1 || camisola > 99)
        {
            throw new ArgumentOutOfRangeException(nameof(camisola), "A camisola deve estar entre 1 e 99.");
        }
        this.camisola = camisola;
        this.posicao = posicao;
    }
    public int Camisola
    {
        get
        {
            return this.camisola;
        }
    }
    public override string Funcao()
    {
        return "Jogador";
    }
}
public class Arbitro : Pessoa
{
    private string categoria;

    public Arbitro(string nome, int idade, string categoria) : base(nome, idade)
    {
        if (categoria != "Regional" && categoria != "Nacional")
        {
            throw new ArgumentException("A categoria deve ser Regional ou Nacional.", nameof(categoria));
        }
        this.categoria = categoria;
    }

    public override string Funcao()
    {
        return "Árbitro";
    }
}
