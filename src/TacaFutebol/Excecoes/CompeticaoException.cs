
public class CompeticaoException : Exception
{
    public CompeticaoException(string mensagem) : base(mensagem) { }
}
public class EquipaCompletaException : CompeticaoException
{
    public EquipaCompletaException(string mensagem) : base(mensagem) { }
}
public class JogadorDuplicadoException : CompeticaoException
{
    public JogadorDuplicadoException(string mensagem) : base(mensagem) { }
}
public class ResultadoInvalidoException : CompeticaoException
{
    public ResultadoInvalidoException(string mensagem) : base(mensagem) { }
}