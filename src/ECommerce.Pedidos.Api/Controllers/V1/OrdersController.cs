using Asp.Versioning;
using ECommerce.Pedidos.Api.Configuracao;
using ECommerce.Pedidos.Api.Contratos.Pedidos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

using ObterPedidoPorIdConsultaAplicacao = ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.ObterPedidoPorId.ObterPedidoPorIdConsulta;
using ObterPedidoPorIdRespostaAplicacao = ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.ObterPedidoPorId.ObterPedidoPorIdResposta;

namespace ECommerce.Pedidos.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/orders")]
public sealed class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ObterPedidoPorIdResposta), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ObterPorId([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var consulta = new ObterPedidoPorIdConsultaAplicacao(id);
        var resultado = await _mediator.Send(consulta, cancellationToken);

        if (!resultado.Sucesso)
        {
            return this.ParaActionResult(resultado);
        }

        ObterPedidoPorIdRespostaAplicacao resposta = resultado.Valor!;

        return Ok(new ObterPedidoPorIdResposta(
            resposta.PedidoId,
            resposta.Status,
            resposta.DataCriacaoUtc,
            resposta.CompradorId,
            resposta.NomeComprador,
            resposta.ValorTotal,
            resposta.Itens.Select(i => new ObterPedidoPorIdItemResposta(
                i.ProdutoId,
                i.NomeProduto,
                i.PrecoUnitario,
                i.Quantidade,
                i.Subtotal)).ToList()));
    }
}
