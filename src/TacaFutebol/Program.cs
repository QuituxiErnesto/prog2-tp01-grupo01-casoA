var torneio = new Torneio();
int escolha;

while (true)
{
    Console.WriteLine("======== M E N U ========");
    Console.WriteLine("1 - Registar equipa");
    Console.WriteLine("2 - Inscrever jogador");
    Console.WriteLine("3 - Registar árbitro");
    Console.WriteLine("4 - Registar jogo");
    Console.WriteLine("5 - Ver tabela classificativa");
    Console.WriteLine("6 - Listar pessoas");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolhe uma opção(1/6): ");

    try
    {
        escolha = Int32.Parse(Console.ReadLine());
        Console.WriteLine();//Proposital

        switch (escolha)
        {
            case 1: //Registar equipa
            Console.Write("Nome da Equipa: ");
            string nomeEquipa = Console.ReadLine();
            Console.Write("Pontos: ");
            int pontos = Int32.Parse(Console.ReadLine());
            Console.Write("Marcados: ");
            int marcados = Int32.Parse(Console.ReadLine());
            Console.Write("Sofridos: ");
            int sofridos = Int32.Parse(Console.ReadLine());
            
            torneio.AdicionarEquipa(new Equipa(nomeEquipa,pontos,marcados,sofridos));
            Console.WriteLine($"Equipa({nomeEquipa}) Registada");
            break;

            case 2:
            Console.Write("Nome do Jogador: ");
            string nomeJogador = Console.ReadLine();
            Console.Write("Idade: ");
            int idade = Int32.Parse(Console.ReadLine());
            Console.Write("Numero da Camisola: ");
            int camisola = Int32.Parse(Console.ReadLine());
            Console.Write("Posicao: ");
            string posicao = Console.ReadLine();
            Console.Write("Nome da Equipa: ");
            string nomeEquipaJogador = Console.ReadLine();
            Equipa equipaJogador = torneio.ProcurarEquipa(nomeEquipaJogador);
            torneio.InscreverJogador(new Jogador(nomeJogador,idade,camisola,posicao), equipaJogador);
            //Ja tem aviso de adicao na Classe Equipa(metodo adicionar jogador)
            break;

            case 3:
            Console.Write("Nome do árbitro: ");
            string nomeArbitro = Console.ReadLine();
            Console.Write("Idade: ");
            int idadeArbitro = Int32.Parse(Console.ReadLine());
            Console.Write("Categoria (Regional/Nacional): ");
            string categoria = Console.ReadLine();

            torneio.RegistarArbitro(new Arbitro(nomeArbitro, idadeArbitro, categoria));
            Console.WriteLine($"Árbitro({nomeArbitro}) Registado");
            break;

            case 4:
            Console.Write("Nome da Equipa da Casa: ");
            string nomeCasa = Console.ReadLine();
            Console.Write("Nome da Equipa Visitante: ");
            string nomeVisitante = Console.ReadLine();
            Console.Write("Nome do Arbitro: ");
            string nomeArbitroJogo = Console.ReadLine();
            Console.Write("Golos da Casa: ");
            int golosCasa = Int32.Parse(Console.ReadLine());
            Console.Write("Golos Visitante: ");
            int golosVisitante = Int32.Parse(Console.ReadLine());

            Equipa equipaCasa = torneio.ProcurarEquipa(nomeCasa);
            Equipa equipaVisitante = torneio.ProcurarEquipa(nomeVisitante);
            Arbitro arbitroJogo = torneio.ProcurarArbitro(nomeArbitroJogo);

            torneio.RegistarJogo(new Jogo(equipaCasa, equipaVisitante, arbitroJogo, golosCasa, golosVisitante));
            equipaCasa.RegistarResultados(golosCasa, golosVisitante); // <-- NOVA
            equipaVisitante.RegistarResultados(golosVisitante, golosCasa); // <-- NOVA
            Console.WriteLine($"Jogo ({nomeCasa} x {nomeVisitante}) Registado");
            break;

            case 5:
            Console.WriteLine("===== TAÇA LUSÍADA DE FUTEBOL 2027 — CLASSIFICAÇÃO =====");
            Console.WriteLine($"{"Pos",-4} {"Equipa",-24} {"Pts",-5} {"Marcados",-10} {"Sofridos"}");
            int pos = 1;
            foreach (Equipa equipa in torneio.OrdemClassificacao())
            {
                Console.WriteLine($"{pos,-4} {equipa.Nome,-24} {equipa.Pontos,-5} {equipa.Marcados,-10} {equipa.Sofridos}");
                pos++;
            }
            break;
            
            case 6:
            Console.WriteLine("===== Lista de Pessoas =====");
            int numero = 1;
            foreach (Pessoa pessoa in torneio.ListaDePessoa())
            {
                Console.WriteLine($"{numero} {pessoa.Nome}");
                numero++;
            }
            break;

            case 0:
            Console.WriteLine("A sair...");
            return;
            
            default:
            Console.WriteLine("Escolha Invalida");
            break;

        
        }
        Console.WriteLine();//Proposital
    }
    catch(CompeticaoException e)
    {
        System.Console.WriteLine($"Erro: {e}");
    }
}

