using ECommerce.Pedidos.Aplicacao.Contratos.Persistencia;
using ECommerce.Pedidos.Dominio.Entidades;

namespace ECommerce.Pedidos.Testes.Fakes;

public sealed class PedidoRepositorioFake : IPedidoRepositorio
{
    private readonly Dictionary<Guid, Pedido> _pedidos = new();

    public int ChamadasCriar { get; private set; }
    public int ChamadasAtualizar { get; private set; }

    public Task<Pedido?> ObterPorIdAsync(Guid pedidoId, CancellationToken cancellationToken)
    {
        _pedidos.TryGetValue(pedidoId, out var pedido);
        return Task.FromResult<Pedido?>(pedido);
    }

    public Task CriarAsync(Pedido pedido, CancellationToken cancellationToken)
    {
        ChamadasCriar++;
        _pedidos[pedido.Id] = pedido;
        return Task.CompletedTask;
    }

    public Task AtualizarAsync(Pedido pedido, CancellationToken cancellationToken)
    {
        ChamadasAtualizar++;
        _pedidos[pedido.Id] = pedido;
        return Task.CompletedTask;
    }

    public Task RemoverAsync(Pedido pedido, CancellationToken cancellationToken)
    {
        _pedidos.Remove(pedido.Id);
        return Task.CompletedTask;
    }

    public void Seed(Pedido pedido)
    {
        _pedidos[pedido.Id] = pedido;
    }
}
