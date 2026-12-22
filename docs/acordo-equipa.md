
# Acordo da equipa — Taça Lusíada de Futebol

**Trabalho Prático 01 — Programação II**  
**Grupo 01 — Caso A**

## 1. Objectivo

Desenvolver uma aplicação de consola em C# para gerir a Taça Lusíada de Futebol. O programa permite registar equipas das turmas, inscrever jogadores, registar árbitros e jogos, consultar a classificação e listar as pessoas da competição.

## 2. Divisão do trabalho

| Módulo | Responsável | Tarefas |
|---|---|---|
| M1 — Pessoas | Quituxi Ernesto | Implementar `Pessoa`, `Jogador` e `Arbitro`. Preparar os dados de teste. |
| M2 — Equipas | Denizio | Implementar `Equipa` e as excepções de equipa completa e jogador duplicado. |
| M3 — Jogos | Pascoal | Implementar `Jogo`, validar os resultados e ligar o registo dos jogos à actualização das estatísticas das equipas. |
| M4 — Gestão e menu | Todos os membros | Implementar `Torneio`, a classificação, o menu em `Program` e o tratamento de excepções. Integrar e testar os módulos em conjunto. |

## 3. Proposta de assinaturas públicas

## M1 — Pessoas

| Classe | Construtores e membros públicos|
| `Pessoa`| `Pessoa(string nome, int idade)`, `string Funcao()`, `string ToString()` |
| `Jogador`| `Jogador(string nome, int idade, int camisola, string posicao)`, `int Camisola { get; }`, `string Funcao()` |
| `Arbitro`| `Arbitro(string nome, int idade, string categoria)`, `string Funcao()` |

`Jogador` e `Arbitro` herdam de `Pessoa` e sobrepõem `Funcao()`. O MEMBRO Quituxi prepara também o método `CarregarDadosDeTeste(Torneio torneio)`, chamado no arranque do programa.

 ## M2-Equipas
| Classe | Construtores e membros públicos |
|---|---|
| `Equipa`|`Equipa(string nome)`, `string Nome { get; }`, `int Pontos { get; }`, `int Marcados { get; }`, `int Sofridos { get; }` |
| `Equipa` | `void AdicionarMembro(Jogador jogador)`, `IReadOnlyList<Jogador> ObterJogadores()`, `void RegistarResultado(int marcados, int sofridos)` |
| `EquipaCompletaException` | `EquipaCompletaException(string mensagem)` |
| `JogadorDuplicadoException` | `JogadorDuplicadoException(string mensagem)` |

# M3 — Jogos

| Classe| Construtores e membros públicos |
|---|---|
| `Jogo` | `Jogo(Equipa equipaCasa, Equipa equipaVisitante, Arbitro arbitro, int golosCasa, int golosVisitante)` |
| `Jogo` | `Equipa EquipaCasa { get; }`, `Equipa EquipaVisitante { get; }`, `int GolosCasa { get; }`, `int GolosVisitante { get; }`|
| `ResultadoInvalidoException`|`ResultadoInvalidoException(string mensagem)`|

### M4 — Gestão e menu

| Classe | Construtores e membros públicos |
|---|---|
| `Torneio`|`Torneio()`, `void RegistarEquipa(Equipa equipa)`, `void RegistarArbitro(Arbitro arbitro)`, `void RegistarJogo(Jogo jogo)`|
| `Torneio` | `IReadOnlyList<Equipa> ObterEquipas()`, `IReadOnlyList<Arbitro> ObterArbitros()`, `List<Equipa> ObterClassificacao()`, `List<Pessoa> ObterPessoas()` |
| `CompeticaoException` | `CompeticaoException(string mensagem)` |
| `Program` | `static void Main()` |

## 4. Como os módulos se ligam

- A `Equipa` consulta `Jogador.Camisola` para verificar se o número já está ocupado naquela equipa. Cada equipa pode ter até 10 jogadores e os números vão de 1 a 99.
- O `Jogo` recebe duas equipas diferentes, um árbitro e os golos de cada equipa. Cada valor do resultado deve estar entre 0 e 20.
- Ao registar um jogo válido, o `Torneio` chama `RegistarResultado` para cada equipa. A vitória vale 3 pontos, o empate vale 1 e a derrota vale 0.
- O `Torneio` ordena a classificação por pontos, do maior para o menor, e reúne os jogadores e os árbitros numa lista de `Pessoa`.
- As três excepções específicas herdam de `CompeticaoException`. O menu apanha essa excepção, mostra a mensagem e permite escolher outra opção.
- Os dados iniciais incluem pelo menos três equipas com dois jogadores cada, um árbitro e um jogo.

## 5. Regras de colaboração

- Cada membro faz os commits da sua parte com a sua conta do GitHub.
- Antes de alterar o código de um colega ou uma assinatura combinada, falamos com o grupo.
- Se uma assinatura mudar, actualizamos este acordo e o diagrama de classes.
- Antes da entrega, testamos em grupo a inscrição de jogadores, o registo de jogos, a classificação e as mensagens de erro.
