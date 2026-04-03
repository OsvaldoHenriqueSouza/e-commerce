using ECommerce.Pedidos.Aplicacao.Resultados;
using FluentValidation;
using MediatR;

namespace ECommerce.Pedidos.Aplicacao.Mediator.Comportamentos;

public sealed class ValidacaoComportamento<TRequisicao, TResposta> : IPipelineBehavior<TRequisicao, TResposta>
    where TRequisicao : notnull
    where TResposta : ResultadoAplicacaoBase
{
    private readonly IEnumerable<IValidator<TRequisicao>> _validadores;

    public ValidacaoComportamento(IEnumerable<IValidator<TRequisicao>> validadores)
    {
        _validadores = validadores;
    }

    public async Task<TResposta> Handle(
        TRequisicao request,
        RequestHandlerDelegate<TResposta> next,
        CancellationToken cancellationToken)
    {
        if (!_validadores.Any())
        {
            return await next();
        }

        var contexto = new ValidationContext<TRequisicao>(request);

        var resultados = await Task.WhenAll(
            _validadores.Select(v => v.ValidateAsync(contexto, cancellationToken)));

        var falhas = resultados
            .SelectMany(r => r.Errors)
            .Where(f => f is not null)
            .ToList();

        if (falhas.Count == 0)
        {
            return await next();
        }

        var erros = falhas
            .Select(f => new ErroAplicacao(
                string.IsNullOrWhiteSpace(f.ErrorCode) ? "validacao" : f.ErrorCode,
                f.ErrorMessage))
            .ToArray();

        return CriarRespostaFalha(erros);
    }

    private static TResposta CriarRespostaFalha(IReadOnlyCollection<ErroAplicacao> erros)
    {
        if (typeof(TResposta) == typeof(ResultadoAplicacao))
        {
            return (TResposta)(object)ResultadoAplicacao.Falha(erros);
        }

        if (typeof(TResposta).IsGenericType && typeof(TResposta).GetGenericTypeDefinition() == typeof(ResultadoAplicacao<>))
        {
            var metodoFalha = typeof(ResultadoAplicacao<>).MakeGenericType(typeof(TResposta).GetGenericArguments()[0])
                .GetMethod(nameof(ResultadoAplicacao<object>.Falha), new[] { typeof(IEnumerable<ErroAplicacao>) });

            if (metodoFalha is null)
            {
                throw new InvalidOperationException("Não foi possível criar ResultadoAplicacao<T> de falha.");
            }

            var instancia = metodoFalha.Invoke(null, new object[] { erros });
            return (TResposta)instancia!;
        }

        throw new InvalidOperationException($"Tipo de resposta '{typeof(TResposta).Name}' não suportado no pipeline de validação.");
    }
}
