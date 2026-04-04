using Asp.Versioning;
using ECommerce.Pedidos.Api.Configuracao;
using ECommerce.Pedidos.Api.Contratos.Pedidos;
using ECommerce.Pedidos.Dominio.Enumeracoes;
using MediatR;
using Microsoft.AspNetCore.Mvc;

using AlterarPedidoComandoAplicacao = ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.AlterarPedido.AlterarPedidoComando;
using AlterarPedidoRespostaAplicacao = ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.AlterarPedido.AlterarPedidoResposta;
using CancelarPedidoComandoAplicacao = ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.CancelarPedido.CancelarPedidoComando;
using ListarPedidosConsultaAplicacao = ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.ListarPedidos.ListarPedidosConsulta;
using ListarPedidosRespostaAplicacao = ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.ListarPedidos.ListarPedidosResposta;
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

    [HttpGet]
    [ProducesResponseType(typeof(ListarPedidosResposta), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Listar(
        [FromQuery] Guid? compradorId,
        [FromQuery] StatusPedido? status,
        CancellationToken cancellationToken)
    {
        var consulta = new ListarPedidosConsultaAplicacao(compradorId, status);
        var resultado = await _mediator.Send(consulta, cancellationToken);

        if (!resultado.Sucesso)
        {
            return this.ParaActionResult(resultado);
        }

        ListarPedidosRespostaAplicacao resposta = resultado.Valor!;

        return Ok(new ListarPedidosResposta(
            resposta.Pedidos.Select(p => new ListarPedidosPedidoResposta(
                p.PedidoId,
                p.Status,
                p.DataCriacaoUtc,
                p.CompradorId,
                p.NomeComprador,
                p.ValorTotal)).ToList()));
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

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(AlterarPedidoResposta), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Alterar(
        [FromRoute] Guid id,
        [FromBody] AlterarPedidoRequisicao requisicao,
        CancellationToken cancellationToken)
    {
        var comando = new AlterarPedidoComandoAplicacao(
            id,
            requisicao.Itens.Select(i => new ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.AlterarPedido.AlterarPedidoItemComando(
                i.ProdutoId,
                i.NomeProduto,
                i.PrecoUnitario,
                i.Quantidade)).ToList());

        var resultado = await _mediator.Send(comando, cancellationToken);

        if (!resultado.Sucesso)
        {
            return this.ParaActionResult(resultado);
        }

        AlterarPedidoRespostaAplicacao resposta = resultado.Valor!;

        return Ok(new AlterarPedidoResposta(
            resposta.PedidoId,
            resposta.Status,
            resposta.ValorTotal));
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Cancelar([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var comando = new CancelarPedidoComandoAplicacao(id);
        var resultado = await _mediator.Send(comando, cancellationToken);

        if (!resultado.Sucesso)
        {
            return this.ParaActionResult(resultado);
        }

        return NoContent();
    }
}
