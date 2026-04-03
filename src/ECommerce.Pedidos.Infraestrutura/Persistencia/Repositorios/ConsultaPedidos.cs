using ECommerce.Pedidos.Aplicacao.Contratos.Persistencia;
using ECommerce.Pedidos.Aplicacao.Contratos.Persistencia.Filtros;
using ECommerce.Pedidos.Dominio.Entidades;
using ECommerce.Pedidos.Infraestrutura.Persistencia.Contextos;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Pedidos.Infraestrutura.Persistencia.Repositorios;

public sealed class ConsultaPedidos : IConsultaPedidos
{
    private readonly PedidosDbContext _dbContext;

    public ConsultaPedidos(PedidosDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Pedido>> ListarAsync(FiltroListagemPedidos filtro, CancellationToken cancellationToken)
    {
        var query = _dbContext.Pedidos
            .AsNoTracking()
            .Include(p => p.Comprador)
            .Include(p => p.Itens)
            .AsQueryable();

        if (filtro.CompradorId.HasValue)
        {
            query = query.Where(p => p.Comprador.Id == filtro.CompradorId.Value);
        }

        if (filtro.Status.HasValue)
        {
            query = query.Where(p => p.Status == filtro.Status.Value);
        }

        if (filtro.DataCriacaoInicioUtc.HasValue)
        {
            query = query.Where(p => p.DataCriacaoUtc >= filtro.DataCriacaoInicioUtc.Value);
        }

        if (filtro.DataCriacaoFimUtc.HasValue)
        {
            query = query.Where(p => p.DataCriacaoUtc <= filtro.DataCriacaoFimUtc.Value);
        }

        return await query
            .OrderByDescending(p => p.DataCriacaoUtc)
            .ToListAsync(cancellationToken);
    }
}
