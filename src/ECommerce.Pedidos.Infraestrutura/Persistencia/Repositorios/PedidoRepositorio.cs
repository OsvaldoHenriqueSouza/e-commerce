using ECommerce.Pedidos.Aplicacao.Contratos.Persistencia;
using ECommerce.Pedidos.Dominio.Entidades;
using ECommerce.Pedidos.Infraestrutura.Persistencia.Contextos;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Pedidos.Infraestrutura.Persistencia.Repositorios;

public sealed class PedidoRepositorio : IPedidoRepositorio
{
    private readonly PedidosDbContext _dbContext;

    public PedidoRepositorio(PedidosDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Pedido?> ObterPorIdAsync(Guid pedidoId, CancellationToken cancellationToken)
    {
        return await _dbContext.Pedidos
            .Include(p => p.Comprador)
            .Include(p => p.Itens)
            .FirstOrDefaultAsync(p => p.Id == pedidoId, cancellationToken);
    }

    public async Task CriarAsync(Pedido pedido, CancellationToken cancellationToken)
    {
        await _dbContext.Pedidos.AddAsync(pedido, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task AtualizarAsync(Pedido pedido, CancellationToken cancellationToken)
    {
        _dbContext.Pedidos.Update(pedido);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoverAsync(Pedido pedido, CancellationToken cancellationToken)
    {
        _dbContext.Pedidos.Update(pedido);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
