using ECommerce.Pedidos.Aplicacao.Mediator.Abstracoes;

namespace ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.AlterarPedido;

public sealed record AlterarPedidoComando(
    Guid PedidoId,
    IReadOnlyList<AlterarPedidoItemComando> Itens
) : IComando<AlterarPedidoResposta>;

public sealed record AlterarPedidoItemComando(
    Guid ProdutoId,
    string NomeProduto,
    decimal PrecoUnitario,
    int Quantidade
);
