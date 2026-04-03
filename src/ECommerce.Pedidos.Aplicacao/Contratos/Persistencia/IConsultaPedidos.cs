using ECommerce.Pedidos.Aplicacao.Contratos.Persistencia.Filtros;
using ECommerce.Pedidos.Dominio.Entidades;

namespace ECommerce.Pedidos.Aplicacao.Contratos.Persistencia;

public interface IConsultaPedidos
{
    Task<IReadOnlyList<Pedido>> ListarAsync(FiltroListagemPedidos filtro, CancellationToken cancellationToken);
}
