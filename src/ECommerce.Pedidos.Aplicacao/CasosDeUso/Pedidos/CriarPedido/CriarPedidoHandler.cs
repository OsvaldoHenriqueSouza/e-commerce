using ECommerce.Pedidos.Aplicacao.Contratos.Persistencia;
using ECommerce.Pedidos.Aplicacao.Resultados;
using ECommerce.Pedidos.Dominio.Entidades;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.CriarPedido;

public sealed class CriarPedidoHandler : IRequestHandler<CriarPedidoComando, ResultadoAplicacao<CriarPedidoResposta>>
{
    private readonly IPedidoRepositorio _pedidoRepositorio;
    private readonly ILogger<CriarPedidoHandler> _logger;

    public CriarPedidoHandler(IPedidoRepositorio pedidoRepositorio, ILogger<CriarPedidoHandler> logger)
    {
        _pedidoRepositorio = pedidoRepositorio;
        _logger = logger;
    }

    public async Task<ResultadoAplicacao<CriarPedidoResposta>> Handle(CriarPedidoComando request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Criando pedido para comprador {CompradorId}", request.CompradorId);

        var resultadoComprador = Comprador.Criar(request.CompradorId, request.NomeComprador);

        if (!resultadoComprador.Sucesso)
        {
            _logger.LogWarning("Falha ao criar pedido: {Codigo} - {Mensagem}", resultadoComprador.Erro!.Codigo, resultadoComprador.Erro!.Mensagem);
            return ResultadoAplicacao<CriarPedidoResposta>.Falha(
                resultadoComprador.Erro!.Codigo,
                resultadoComprador.Erro!.Mensagem);
        }

        var itens = new List<ItemPedido>(request.Itens.Count);

        foreach (var item in request.Itens)
        {
            var resultadoItem = ItemPedido.Criar(item.ProdutoId, item.NomeProduto, item.PrecoUnitario, item.Quantidade);

            if (!resultadoItem.Sucesso)
            {
                _logger.LogWarning("Falha ao criar item do pedido: {Codigo} - {Mensagem}", resultadoItem.Erro!.Codigo, resultadoItem.Erro!.Mensagem);
                return ResultadoAplicacao<CriarPedidoResposta>.Falha(
                    resultadoItem.Erro!.Codigo,
                    resultadoItem.Erro!.Mensagem);
            }

            itens.Add(resultadoItem.Valor!);
        }

        var pedidoId = Guid.NewGuid();
        var resultadoPedido = Pedido.Criar(pedidoId, resultadoComprador.Valor!, itens);

        if (!resultadoPedido.Sucesso)
        {
            _logger.LogWarning("Falha ao criar pedido: {Codigo} - {Mensagem}", resultadoPedido.Erro!.Codigo, resultadoPedido.Erro!.Mensagem);
            return ResultadoAplicacao<CriarPedidoResposta>.Falha(
                resultadoPedido.Erro!.Codigo,
                resultadoPedido.Erro!.Mensagem);
        }

        await _pedidoRepositorio.CriarAsync(resultadoPedido.Valor!, cancellationToken);

        _logger.LogInformation("Pedido {PedidoId} criado com sucesso. Valor total: {ValorTotal}", resultadoPedido.Valor!.Id, resultadoPedido.Valor!.ValorTotal);

        var resposta = new CriarPedidoResposta(
            resultadoPedido.Valor!.Id,
            resultadoPedido.Valor!.Status,
            resultadoPedido.Valor!.ValorTotal);

        return ResultadoAplicacao<CriarPedidoResposta>.Ok(resposta);
    }
}
