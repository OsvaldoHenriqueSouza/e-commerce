using ECommerce.Pedidos.Aplicacao.Resultados;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Pedidos.Api.Configuracao;

public static class MapeamentoResultadoAplicacao
{
    public static IActionResult ParaActionResult<TResposta>(this ControllerBase controller, ResultadoAplicacao<TResposta> resultado)
    {
        if (resultado.Sucesso)
        {
            return controller.Ok(resultado.Valor);
        }

        var statusCode = resultado.Erros.Any(e => e.Codigo == "pedido.nao_encontrado")
            ? StatusCodes.Status404NotFound
            : StatusCodes.Status400BadRequest;

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = statusCode == StatusCodes.Status404NotFound ? "Recurso não encontrado" : "Falha de validação",
            Detail = statusCode == StatusCodes.Status404NotFound ? "O pedido informado não foi encontrado." : "A requisição contém dados inválidos.",
            Type = statusCode == StatusCodes.Status404NotFound ? "https://httpstatuses.com/404" : "https://httpstatuses.com/400"
        };

        problemDetails.Extensions["erros"] = resultado.Erros
            .Select(e => new { codigo = e.Codigo, mensagem = e.Mensagem })
            .ToArray();

        return statusCode == StatusCodes.Status404NotFound
            ? controller.NotFound(problemDetails)
            : controller.BadRequest(problemDetails);
    }

    public static IActionResult ParaActionResult(this ControllerBase controller, ResultadoAplicacao resultado)
    {
        if (resultado.Sucesso)
        {
            return controller.NoContent();
        }

        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Falha de validação",
            Detail = "A requisição contém dados inválidos.",
            Type = "https://httpstatuses.com/400"
        };

        problemDetails.Extensions["erros"] = resultado.Erros
            .Select(e => new { codigo = e.Codigo, mensagem = e.Mensagem })
            .ToArray();

        return controller.BadRequest(problemDetails);
    }
}
