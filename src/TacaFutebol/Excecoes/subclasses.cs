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
public class NomeInvalidoException : CompeticaoException
{
    public NomeInvalidoException(string mensagem) : base(mensagem) { }
}
public class EquipaInvalidaException : CompeticaoException
{
    public EquipaInvalidaException(string mensagem) : base(mensagem) { }
}
public class ArbitroInvalidoException : CompeticaoException
{
    public ArbitroInvalidoException(string mensagem) : base(mensagem) { }
}