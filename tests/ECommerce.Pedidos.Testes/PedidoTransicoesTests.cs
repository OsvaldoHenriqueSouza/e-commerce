using ECommerce.Pedidos.Dominio.Enumeracoes;
using ECommerce.Pedidos.Testes.Builders;

namespace ECommerce.Pedidos.Testes;

public sealed class PedidoTransicoesTests
{
    [Fact]
    public void Processar_deve_transicionar_de_Iniciado_para_Processado()
    {
        var pedido = PedidoBuilder.NovoPedidoIniciado();

        var resultado = pedido.Processar();

        Assert.True(resultado.Sucesso);
        Assert.Equal(StatusPedido.Processado, pedido.Status);
    }

    [Fact]
    public void Enviar_deve_falhar_quando_status_nao_for_Processado()
    {
        var pedido = PedidoBuilder.NovoPedidoIniciado();

        var resultado = pedido.Enviar();

        Assert.False(resultado.Sucesso);
        Assert.Equal("pedido.transicao_invalida", resultado.Erro?.Codigo);
        Assert.Equal(StatusPedido.Iniciado, pedido.Status);
    }

    [Fact]
    public void Cancelar_deve_falhar_quando_status_for_Enviado()
    {
        var pedido = PedidoBuilder.NovoPedidoIniciado();
        Assert.True(pedido.Processar().Sucesso);
        Assert.True(pedido.Enviar().Sucesso);

        var resultado = pedido.Cancelar();

        Assert.False(resultado.Sucesso);
        Assert.Equal("pedido.transicao_invalida", resultado.Erro?.Codigo);
        Assert.Equal(StatusPedido.Enviado, pedido.Status);
    }

    [Fact]
    public void Cancelar_deve_transicionar_quando_status_for_Iniciado()
    {
        var pedido = PedidoBuilder.NovoPedidoIniciado();

        var resultado = pedido.Cancelar();

        Assert.True(resultado.Sucesso);
        Assert.Equal(StatusPedido.Cancelado, pedido.Status);
    }
}
