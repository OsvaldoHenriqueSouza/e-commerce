using ECommerce.Pedidos.Dominio.Entidades;

namespace ECommerce.Pedidos.Testes.Builders;

public static class PedidoBuilder
{
    public static Comprador NovoComprador(Guid? id = null, string? nome = null)
    {
        var compradorId = id ?? Guid.NewGuid();
        var compradorNome = nome ?? "Comprador";
        return new Comprador(compradorId, compradorNome);
    }

    public static ItemPedido NovoItem(Guid? produtoId = null, string? nomeProduto = null, decimal precoUnitario = 10m, int quantidade = 1)
    {
        var id = produtoId ?? Guid.NewGuid();
        var nome = nomeProduto ?? "Produto";
        return new ItemPedido(id, nome, precoUnitario, quantidade);
    }

    public static Pedido NovoPedidoIniciado(Guid? pedidoId = null)
    {
        var id = pedidoId ?? Guid.NewGuid();
        var comprador = NovoComprador();
        var itens = new[] { NovoItem(precoUnitario: 10m, quantidade: 2) };

        var resultado = Pedido.Criar(id, comprador, itens);
        if (!resultado.Sucesso)
        {
            throw new InvalidOperationException("Falha ao criar pedido de teste.");
        }

        return resultado.Valor!;
    }
}
