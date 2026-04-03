namespace ECommerce.Pedidos.Aplicacao.Resultados;

public abstract class ResultadoAplicacaoBase
{
    protected ResultadoAplicacaoBase(bool sucesso, IReadOnlyCollection<ErroAplicacao> erros)
    {
        Sucesso = sucesso;
        Erros = erros;
    }

    public bool Sucesso { get; }
    public IReadOnlyCollection<ErroAplicacao> Erros { get; }
}

public sealed class ResultadoAplicacao : ResultadoAplicacaoBase
{
    private ResultadoAplicacao(bool sucesso, IReadOnlyCollection<ErroAplicacao> erros)
        : base(sucesso, erros)
    {
    }

    public static ResultadoAplicacao Ok() => new(true, Array.Empty<ErroAplicacao>());

    public static ResultadoAplicacao Falha(params ErroAplicacao[] erros) =>
        new(false, erros);

    public static ResultadoAplicacao Falha(IEnumerable<ErroAplicacao> erros) =>
        new(false, erros.ToArray());

    public static ResultadoAplicacao Falha(string codigo, string mensagem) =>
        new(false, new[] { new ErroAplicacao(codigo, mensagem) });
}

public sealed class ResultadoAplicacao<T> : ResultadoAplicacaoBase
{
    private ResultadoAplicacao(bool sucesso, T? valor, IReadOnlyCollection<ErroAplicacao> erros)
        : base(sucesso, erros)
    {
        Valor = valor;
    }

    public T? Valor { get; }

    public static ResultadoAplicacao<T> Ok(T valor) => new(true, valor, Array.Empty<ErroAplicacao>());

    public static ResultadoAplicacao<T> Falha(params ErroAplicacao[] erros) =>
        new(false, default, erros);

    public static ResultadoAplicacao<T> Falha(IEnumerable<ErroAplicacao> erros) =>
        new(false, default, erros.ToArray());

    public static ResultadoAplicacao<T> Falha(string codigo, string mensagem) =>
        new(false, default, new[] { new ErroAplicacao(codigo, mensagem) });
}
