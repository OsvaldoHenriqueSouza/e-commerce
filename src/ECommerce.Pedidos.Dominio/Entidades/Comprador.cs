using ECommerce.Pedidos.Dominio.Resultados;

namespace ECommerce.Pedidos.Dominio.Entidades;

public sealed class Comprador
{
    private Comprador()
    {
        Id = Guid.Empty;
        Nome = string.Empty;
    }

    public Comprador(Guid id, string nome)
    {
        Id = id;
        Nome = nome;
    }

    public Guid Id { get; private set; }
    public string Nome { get; private set; }

    public static ResultadoDominio<Comprador> Criar(Guid id, string nome)
    {
        if (id == Guid.Empty)
        {
            return ResultadoDominio<Comprador>.Falha("comprador.id_invalido", "Id do comprador é obrigatório.");
        }

        if (string.IsNullOrWhiteSpace(nome))
        {
            return ResultadoDominio<Comprador>.Falha("comprador.nome_obrigatorio", "Nome do comprador é obrigatório.");
        }

        return ResultadoDominio<Comprador>.Ok(new Comprador(id, nome.Trim()));
    }
}
