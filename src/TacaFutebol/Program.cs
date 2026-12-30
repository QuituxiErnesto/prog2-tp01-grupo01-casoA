var torneio = new Torneio();
int escolha;

while (true)
{
    Console.WriteLine("MENU");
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
        Console.WriteLine($"Jogador {nomeJogador} Inscrito");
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

        default:
        Console.WriteLine("Escolha Invalida");
        break;

        
    }
    }
    catch(CompeticaoException e)
    {
        System.Console.WriteLine($"Erro: {e}");
    }
}









/* var e1 = new Equipa("Barca",5,3,1);
var e2 = new Equipa("Real Madrid",5,3,1);
var j1 = new Jogador("Jose",25,1,"lateral");
var j2 = new Jogador("Andre",18,6,"lateral");
var j3 = new Jogador("Joao",26,5,"lateral");
var j4 = new Jogador("Adao",19,3,"lateral");
var j5 = new Jogador("Bores",22,2,"lateral");
var j6 = new Jogador("Bores",21,4,"Core");

e1.AdicionarMembro(j1);
e1.AdicionarMembro(j2);
e1.AdicionarMembro(j3);
e2.AdicionarMembro(j4);
e2.AdicionarMembro(j5);
e2.AdicionarMembro(j6);

e1.MostarEquipa();
e2.MostarEquipa();
var a1 = new Arbitro("Jose", 25,"Regional");
var jg1 = new Jogo(e1,e2,a1,3,2);
*/
