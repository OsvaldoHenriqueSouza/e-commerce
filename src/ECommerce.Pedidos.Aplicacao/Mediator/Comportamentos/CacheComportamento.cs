using ECommerce.Pedidos.Aplicacao.Mediator.Abstracoes;
using ECommerce.Pedidos.Aplicacao.Resultados;
using MediatR;
using Microsoft.Extensions.Caching.Memory;

namespace ECommerce.Pedidos.Aplicacao.Mediator.Comportamentos;

public sealed class CacheComportamento<TRequest, TResposta> : IPipelineBehavior<TRequest, ResultadoAplicacao<TResposta>>
    where TRequest : IRequest<ResultadoAplicacao<TResposta>>
{
    private readonly IMemoryCache _memoryCache;

    public CacheComportamento(IMemoryCache memoryCache)
    {
        _memoryCache = memoryCache;
    }

    public async Task<ResultadoAplicacao<TResposta>> Handle(
        TRequest request,
        RequestHandlerDelegate<ResultadoAplicacao<TResposta>> next,
        CancellationToken cancellationToken)
    {
        if (request is not IConsultaCacheavel consultaCacheavel)
        {
            return await next();
        }

        if (_memoryCache.TryGetValue(consultaCacheavel.ChaveCache, out TResposta? respostaCache)
            && respostaCache is not null)
        {
            return ResultadoAplicacao<TResposta>.Ok(respostaCache);
        }

        var resultado = await next();

        if (!resultado.Sucesso || resultado.Valor is null)
        {
            return resultado;
        }

        _memoryCache.Set(
            consultaCacheavel.ChaveCache,
            resultado.Valor,
            new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = consultaCacheavel.DuracaoCache
            });

        return resultado;
    }
}
