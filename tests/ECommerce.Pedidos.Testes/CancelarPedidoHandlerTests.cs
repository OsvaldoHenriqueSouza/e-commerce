using ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.CancelarPedido;
using ECommerce.Pedidos.Dominio.Enumeracoes;
using ECommerce.Pedidos.Testes.Builders;
using ECommerce.Pedidos.Testes.Fakes;
using Microsoft.Extensions.Logging.Abstractions;

namespace ECommerce.Pedidos.Testes;

public sealed class CancelarPedidoHandlerTests
{
    [Fact]
    public async Task Deve_retornar_falha_quando_pedido_nao_existir()
    {
        var repo = new PedidoRepositorioFake();
        var cache = new PedidoCacheFake();
        var handler = new CancelarPedidoHandler(repo, cache, NullLogger<CancelarPedidoHandler>.Instance);

        var cmd = new CancelarPedidoComando(Guid.NewGuid());
        var resultado = await handler.Handle(cmd, CancellationToken.None);

        Assert.False(resultado.Sucesso);
        Assert.Contains(resultado.Erros, e => e.Codigo == "pedido.nao_encontrado");
        Assert.Empty(cache.InvalidacoesPorId);
    }

    [Fact]
    public async Task Deve_cancelar_quando_status_for_iniciado()
    {
        var pedido = PedidoBuilder.NovoPedidoIniciado();

        var repo = new PedidoRepositorioFake();
        repo.Seed(pedido);

        var cache = new PedidoCacheFake();
        var handler = new CancelarPedidoHandler(repo, cache, NullLogger<CancelarPedidoHandler>.Instance);

        var cmd = new CancelarPedidoComando(pedido.Id);
        var resultado = await handler.Handle(cmd, CancellationToken.None);

        Assert.True(resultado.Sucesso);
        Assert.NotNull(resultado.Valor);
        Assert.Equal(pedido.Id, resultado.Valor!.PedidoId);
        Assert.Equal(StatusPedido.Cancelado, pedido.Status);
        Assert.Equal(1, repo.ChamadasAtualizar);
        Assert.Contains(cache.InvalidacoesPorId, id => id == pedido.Id);
    }

    [Fact]
    public async Task Deve_falhar_quando_pedido_estiver_enviado()
    {
        var pedido = PedidoBuilder.NovoPedidoIniciado();
        Assert.True(pedido.Processar().Sucesso);
        Assert.True(pedido.Enviar().Sucesso);
        Assert.Equal(StatusPedido.Enviado, pedido.Status);

        var repo = new PedidoRepositorioFake();
        repo.Seed(pedido);

        var cache = new PedidoCacheFake();
        var handler = new CancelarPedidoHandler(repo, cache, NullLogger<CancelarPedidoHandler>.Instance);

        var cmd = new CancelarPedidoComando(pedido.Id);
        var resultado = await handler.Handle(cmd, CancellationToken.None);

        Assert.False(resultado.Sucesso);
        Assert.Contains(resultado.Erros, e => e.Codigo == "pedido.transicao_invalida");
        Assert.DoesNotContain(cache.InvalidacoesPorId, id => id == pedido.Id);
    }
}
