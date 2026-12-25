
namespace TacaFutebol
{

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
}