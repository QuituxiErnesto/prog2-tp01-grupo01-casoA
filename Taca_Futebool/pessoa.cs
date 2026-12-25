namespace TacaFutebol
{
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
            return $"{this.nome}, {this.idade} anos — {this.Funcao()}";
        }
    }
            
 }