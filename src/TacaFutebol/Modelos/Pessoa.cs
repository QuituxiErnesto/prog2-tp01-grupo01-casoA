
public class Pessoa
{
    private string nome;
    public string Nome
    {
        get{return nome;}
    }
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
