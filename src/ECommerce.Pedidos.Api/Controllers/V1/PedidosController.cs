using Asp.Versioning;
using ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.CriarPedido;
using ECommerce.Pedidos.Api.Configuracao;
using MediatR;
using Microsoft.AspNetCore.Mvc;

using CriarPedidoRespostaAplicacao = ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.CriarPedido.CriarPedidoResposta;
using CriarPedidoRequisicaoApi = ECommerce.Pedidos.Api.Contratos.Pedidos.CriarPedidoRequisicao;
using CriarPedidoRespostaApi = ECommerce.Pedidos.Api.Contratos.Pedidos.CriarPedidoResposta;

namespace ECommerce.Pedidos.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/pedidos")]
public sealed class PedidosController : ControllerBase
{
    private readonly IMediator _mediator;

    public PedidosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [ProducesResponseType(typeof(CriarPedidoRespostaApi), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Criar([FromBody] CriarPedidoRequisicaoApi requisicao, CancellationToken cancellationToken)
    {
        var comando = new CriarPedidoComando(
            requisicao.CompradorId,
            requisicao.NomeComprador,
            requisicao.Itens.Select(i => new CriarPedidoItemComando(i.ProdutoId, i.NomeProduto, i.PrecoUnitario, i.Quantidade)).ToList());

        var resultado = await _mediator.Send(comando, cancellationToken);

        if (!resultado.Sucesso)
        {
            return this.ParaActionResult(resultado);
        }

        CriarPedidoRespostaAplicacao resposta = resultado.Valor!;
        var location = $"/api/v1/pedidos/{resposta.PedidoId}";

        return Created(location, new CriarPedidoRespostaApi(resposta.PedidoId, resposta.Status, resposta.ValorTotal));
    }
}
