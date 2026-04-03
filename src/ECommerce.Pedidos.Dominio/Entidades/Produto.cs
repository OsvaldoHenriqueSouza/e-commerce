using ECommerce.Pedidos.Dominio.Resultados;

namespace ECommerce.Pedidos.Dominio.Entidades;

public sealed class Produto
{
    private Produto()
    {
        Id = Guid.Empty;
        Nome = string.Empty;
        Preco = 0;
    }

    public Produto(Guid id, string nome, decimal preco)
    {
        Id = id;
        Nome = nome;
        Preco = preco;
    }

    public Guid Id { get; private set; }
    public string Nome { get; private set; }
    public decimal Preco { get; private set; }

    public static ResultadoDominio<Produto> Criar(Guid id, string nome, decimal preco)
    {
        if (id == Guid.Empty)
        {
            return ResultadoDominio<Produto>.Falha("produto.id_invalido", "Id do produto é obrigatório.");
        }

        if (string.IsNullOrWhiteSpace(nome))
        {
            return ResultadoDominio<Produto>.Falha("produto.nome_obrigatorio", "Nome do produto é obrigatório.");
        }

        if (preco <= 0)
        {
            return ResultadoDominio<Produto>.Falha("produto.preco_invalido", "Preço do produto deve ser maior que zero.");
        }

        return ResultadoDominio<Produto>.Ok(new Produto(id, nome.Trim(), preco));
    }
}
