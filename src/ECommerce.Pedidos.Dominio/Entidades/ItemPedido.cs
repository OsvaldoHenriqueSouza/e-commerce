using ECommerce.Pedidos.Dominio.Resultados;

namespace ECommerce.Pedidos.Dominio.Entidades;

public sealed class ItemPedido
{
    private ItemPedido()
    {
        ProdutoId = Guid.Empty;
        NomeProduto = string.Empty;
        PrecoUnitario = 0;
        Quantidade = 0;
    }

    public ItemPedido(Guid produtoId, string nomeProduto, decimal precoUnitario, int quantidade)
    {
        ProdutoId = produtoId;
        NomeProduto = nomeProduto;
        PrecoUnitario = precoUnitario;
        Quantidade = quantidade;
    }

    public Guid ProdutoId { get; private set; }
    public string NomeProduto { get; private set; }
    public decimal PrecoUnitario { get; private set; }
    public int Quantidade { get; private set; }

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
