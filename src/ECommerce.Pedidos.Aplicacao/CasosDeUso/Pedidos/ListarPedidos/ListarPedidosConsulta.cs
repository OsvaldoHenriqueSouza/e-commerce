using ECommerce.Pedidos.Aplicacao.Mediator.Abstracoes;
using ECommerce.Pedidos.Dominio.Enumeracoes;

namespace ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.ListarPedidos;

public sealed record ListarPedidosConsulta(
    Guid? CompradorId,
    StatusPedido? Status
) : IConsulta<ListarPedidosResposta>, IConsultaCacheavel
{
    public string ChaveCache => $"pedidos:listar:comprador:{CompradorId?.ToString() ?? "todos"}:status:{Status?.ToString() ?? "todos"}";

    public TimeSpan DuracaoCache => TimeSpan.FromSeconds(30);
}
