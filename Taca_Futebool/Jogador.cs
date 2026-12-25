namespace TacaFutebol
{
    public class Jogador : Pessoa
    {
        private int camisola;
        private string posicao;

        public Jogador(string nome, int idade, int camisola, string posicao)
            : base(nome, idade)
        { 
            if (camisola < 1 || camisola > 99)
{
    throw new System.ArgumentOutOfRangeException(
        nameof(camisola), "A camisola deve estar entre 1 e 99.");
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
}