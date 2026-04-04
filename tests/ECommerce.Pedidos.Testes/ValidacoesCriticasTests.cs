using ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.AlterarPedido;
using ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.CancelarPedido;
using ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.CriarPedido;

namespace ECommerce.Pedidos.Testes;

public sealed class ValidacoesCriticasTests
{
    [Fact]
    public void CriarPedidoValidador_deve_retornar_erro_quando_CompradorId_for_vazio()
    {
        var validator = new CriarPedidoValidador();
        var cmd = new CriarPedidoComando(Guid.Empty, "Fulano", new List<CriarPedidoItemComando> { new(Guid.NewGuid(), "Produto", 10m, 1) });

        var resultado = validator.Validate(cmd);

        Assert.False(resultado.IsValid);
        Assert.Contains(resultado.Errors, e => e.ErrorCode == "comprador.id_invalido");
    }

    [Fact]
    public void CriarPedidoValidador_deve_retornar_erro_quando_sem_itens()
    {
        var validator = new CriarPedidoValidador();
        var cmd = new CriarPedidoComando(Guid.NewGuid(), "Fulano", new List<CriarPedidoItemComando>());

        var resultado = validator.Validate(cmd);

        Assert.False(resultado.IsValid);
        Assert.Contains(resultado.Errors, e => e.ErrorCode == "pedido.sem_itens");
    }

    [Fact]
    public void AlterarPedidoValidador_deve_retornar_erro_quando_PedidoId_for_vazio()
    {
        var validator = new AlterarPedidoValidador();
        var cmd = new AlterarPedidoComando(Guid.Empty, new List<AlterarPedidoItemComando> { new(Guid.NewGuid(), "Produto", 10m, 1) });

        var resultado = validator.Validate(cmd);

        Assert.False(resultado.IsValid);
        Assert.Contains(resultado.Errors, e => e.ErrorCode == "pedido.id_invalido");
    }

    [Fact]
    public void CancelarPedidoValidador_deve_retornar_erro_quando_PedidoId_for_vazio()
    {
        var validator = new CancelarPedidoValidador();
        var cmd = new CancelarPedidoComando(Guid.Empty);

        var resultado = validator.Validate(cmd);

        Assert.False(resultado.IsValid);
        Assert.Contains(resultado.Errors, e => e.ErrorCode == "pedido.id_invalido");
    }
}
