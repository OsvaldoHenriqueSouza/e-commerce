using ECommerce.Pedidos.Dominio.Resultados;

namespace ECommerce.Pedidos.Dominio.Entidades;

public sealed class ItemPedido
{
    public ItemPedido(Guid produtoId, string nomeProduto, decimal precoUnitario, int quantidade)
    {
        ProdutoId = produtoId;
        NomeProduto = nomeProduto;
        PrecoUnitario = precoUnitario;
        Quantidade = quantidade;
    }

    public Guid ProdutoId { get; }
    public string NomeProduto { get; }
    public decimal PrecoUnitario { get; }
    public int Quantidade { get; }

    public decimal Subtotal => PrecoUnitario * Quantidade;

    public static ResultadoDominio<ItemPedido> Criar(Guid produtoId, string nomeProduto, decimal precoUnitario, int quantidade)
    {
        if (produtoId == Guid.Empty)
        {
            return ResultadoDominio<ItemPedido>.Falha("item_pedido.produto_id_invalido", "ProdutoId é obrigatório.");
        }

        if (string.IsNullOrWhiteSpace(nomeProduto))
        {
            return ResultadoDominio<ItemPedido>.Falha("item_pedido.nome_produto_obrigatorio", "Nome do produto é obrigatório.");
        }

        if (precoUnitario <= 0)
        {
            return ResultadoDominio<ItemPedido>.Falha("item_pedido.preco_unitario_invalido", "Preço unitário deve ser maior que zero.");
        }

        if (quantidade <= 0)
        {
            return ResultadoDominio<ItemPedido>.Falha("item_pedido.quantidade_invalida", "Quantidade deve ser maior que zero.");
        }

        return ResultadoDominio<ItemPedido>.Ok(new ItemPedido(produtoId, nomeProduto.Trim(), precoUnitario, quantidade));
    }
}
