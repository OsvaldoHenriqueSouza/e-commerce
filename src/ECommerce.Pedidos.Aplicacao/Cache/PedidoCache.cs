using System.Collections.Concurrent;
using ECommerce.Pedidos.Aplicacao.Contratos.Cache;
using Microsoft.Extensions.Caching.Memory;

namespace ECommerce.Pedidos.Aplicacao.Cache;

public sealed class PedidoCache : IPedidoCache
{
    private readonly IMemoryCache _memoryCache;
    private readonly ConcurrentDictionary<string, byte> _chavesListagem = new();

    public PedidoCache(IMemoryCache memoryCache)
    {
        _memoryCache = memoryCache;
    }

    public string ChavePedidoPorId(Guid pedidoId) => $"pedidos:obter:{pedidoId}";

    public void RegistrarChaveListagem(string chave)
    {
        _chavesListagem.TryAdd(chave, 0);
    }

    public void InvalidarPorPedidoId(Guid pedidoId)
    {
        _memoryCache.Remove(ChavePedidoPorId(pedidoId));
        InvalidarListagens();
    }

    public void InvalidarListagens()
    {
        foreach (var chave in _chavesListagem.Keys)
        {
            _memoryCache.Remove(chave);
        }

        _chavesListagem.Clear();
    }
}
