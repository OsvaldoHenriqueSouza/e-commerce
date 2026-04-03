using Microsoft.EntityFrameworkCore;

namespace ECommerce.Pedidos.Infraestrutura.Persistencia.Contextos;

public sealed class PedidosDbContext : DbContext
{
    public PedidosDbContext(DbContextOptions<PedidosDbContext> options)
        : base(options)
    {
    }
}
