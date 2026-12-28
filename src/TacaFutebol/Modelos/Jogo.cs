public class Jogo
{
    private Equipa equipaCasa;
    private Equipa equipaVisitante;
    private Arbitro arbitro;
    private int golosCasa;
    private int golosVisitantes;
    public Jogo(Equipa equipaCasa, Equipa equipaVisitante, Arbitro arbitro, int golosCasa, int golosVisitantes)
    {
        this.equipaCasa = equipaCasa;
        this.equipaVisitante = equipaVisitante;
        this.arbitro = arbitro;
        if(golosCasa < 0 || 20 < golosCasa)
        {
            throw new ResultadoInvalidoException("Resultado invalido");
        }
        else
        {
            this.golosCasa = golosCasa;
        }
        if(golosVisitantes < 0 || 20 < golosVisitantes)
        {
            throw new ResultadoInvalidoException("Resultado invalido");
        }
        else
        {
            this.golosVisitantes = golosVisitantes;
        }
    }
}