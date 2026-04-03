using ECommerce.Pedidos.Dominio.Entidades;

namespace ECommerce.Pedidos.Aplicacao.Contratos.Persistencia;

public interface IPedidoRepositorio
{
    Task<Pedido?> ObterPorIdAsync(Guid pedidoId, CancellationToken cancellationToken);

    Task CriarAsync(Pedido pedido, CancellationToken cancellationToken);

    Task AtualizarAsync(Pedido pedido, CancellationToken cancellationToken);

    Task RemoverAsync(Pedido pedido, CancellationToken cancellationToken);
}
