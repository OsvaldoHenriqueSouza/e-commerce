namespace ECommerce.Pedidos.Dominio.Resultados;

public sealed class ResultadoDominio
{
    private ResultadoDominio(bool sucesso, ErroDominio? erro)
    {
        Sucesso = sucesso;
        Erro = erro;
    }

    public bool Sucesso { get; }
    public ErroDominio? Erro { get; }

    public static ResultadoDominio Ok() => new(true, null);

    public static ResultadoDominio Falha(string codigo, string mensagem) =>
        new(false, new ErroDominio(codigo, mensagem));
}

public sealed class ResultadoDominio<T>
{
    private ResultadoDominio(bool sucesso, T? valor, ErroDominio? erro)
    {
        Sucesso = sucesso;
        Valor = valor;
        Erro = erro;
    }

    public bool Sucesso { get; }
    public T? Valor { get; }
    public ErroDominio? Erro { get; }

    public static ResultadoDominio<T> Ok(T valor) => new(true, valor, null);

    public static ResultadoDominio<T> Falha(string codigo, string mensagem) =>
        new(false, default, new ErroDominio(codigo, mensagem));
}
