using ECommerce.Pedidos.Dominio.Enumeracoes;

namespace ECommerce.Pedidos.Aplicacao.Contratos.Persistencia.Filtros;

public sealed record FiltroListagemPedidos(
    Guid? CompradorId,
    StatusPedido? Status,
    DateTimeOffset? DataCriacaoInicioUtc,
    DateTimeOffset? DataCriacaoFimUtc
);
