namespace ECommerce.Pedidos.Aplicacao.Contratos.Cache;

public interface IPedidoCache
{
    string ChavePedidoPorId(Guid pedidoId);
    void RegistrarChaveListagem(string chave);
    void InvalidarPorPedidoId(Guid pedidoId);
    void InvalidarListagens();
}
