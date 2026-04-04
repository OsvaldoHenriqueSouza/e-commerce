using ECommerce.Pedidos.Aplicacao.Contratos.Cache;

namespace ECommerce.Pedidos.Testes.Fakes;

public sealed class PedidoCacheFake : IPedidoCache
{
    public List<Guid> InvalidacoesPorId { get; } = new();
    public List<string> ChavesListagemRegistradas { get; } = new();
    public int ChamadasInvalidarListagens { get; private set; }

    public string ChavePedidoPorId(Guid pedidoId) => $"pedidos:obter:{pedidoId}";

    public void RegistrarChaveListagem(string chave)
    {
        ChavesListagemRegistradas.Add(chave);
    }

    public void InvalidarPorPedidoId(Guid pedidoId)
    {
        InvalidacoesPorId.Add(pedidoId);
    }

    public void InvalidarListagens()
    {
        ChamadasInvalidarListagens++;
    }
}
