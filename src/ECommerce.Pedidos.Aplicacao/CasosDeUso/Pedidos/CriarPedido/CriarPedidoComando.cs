using ECommerce.Pedidos.Aplicacao.Mediator.Abstracoes;

namespace ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.CriarPedido;

public sealed record CriarPedidoComando(
    Guid CompradorId,
    string NomeComprador,
    IReadOnlyList<CriarPedidoItemComando> Itens
) : IComando<CriarPedidoResposta>;

public sealed record CriarPedidoItemComando(
    Guid ProdutoId,
    string NomeProduto,
    decimal PrecoUnitario,
    int Quantidade
);
