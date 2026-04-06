using ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.AlterarPedido;
using ECommerce.Pedidos.Dominio.Enumeracoes;
using ECommerce.Pedidos.Testes.Builders;
using ECommerce.Pedidos.Testes.Fakes;
using Microsoft.Extensions.Logging.Abstractions;

namespace ECommerce.Pedidos.Testes;

public sealed class AlterarPedidoHandlerTests
{
    [Fact]
    public async Task Deve_retornar_404_quando_pedido_nao_existir()
    {
        var repo = new PedidoRepositorioFake();
        var cache = new PedidoCacheFake();
        var handler = new AlterarPedidoHandler(repo, cache, NullLogger<AlterarPedidoHandler>.Instance);

        var cmd = new AlterarPedidoComando(
            PedidoId: Guid.NewGuid(),
            Itens: new List<AlterarPedidoItemComando>
            {
                new(Guid.NewGuid(), "Produto", 10m, 1)
            });

        var resultado = await handler.Handle(cmd, CancellationToken.None);

        Assert.False(resultado.Sucesso);
        Assert.Contains(resultado.Erros, e => e.Codigo == "pedido.nao_encontrado");
        Assert.Empty(cache.InvalidacoesPorId);
    }

    [Fact]
    public async Task Deve_alterar_itens_e_invalidar_cache_quando_pedido_estiver_iniciado()
    {
        var pedido = PedidoBuilder.NovoPedidoIniciado();

        var repo = new PedidoRepositorioFake();
        repo.Seed(pedido);

        var cache = new PedidoCacheFake();
        var handler = new AlterarPedidoHandler(repo, cache, NullLogger<AlterarPedidoHandler>.Instance);

        var cmd = new AlterarPedidoComando(
            PedidoId: pedido.Id,
            Itens: new List<AlterarPedidoItemComando>
            {
                new(Guid.NewGuid(), "Produto A", 5m, 2),
                new(Guid.NewGuid(), "Produto B", 3m, 1)
            });

        var resultado = await handler.Handle(cmd, CancellationToken.None);

        Assert.True(resultado.Sucesso);
        Assert.NotNull(resultado.Valor);
        Assert.Equal(StatusPedido.Iniciado, resultado.Valor!.Status);
        Assert.Equal(13m, resultado.Valor!.ValorTotal);
        Assert.Equal(1, repo.ChamadasAtualizar);
        Assert.Contains(cache.InvalidacoesPorId, id => id == pedido.Id);
    }

    [Fact]
    public async Task Deve_falhar_quando_pedido_nao_puder_ser_alterado()
    {
        var pedido = PedidoBuilder.NovoPedidoIniciado();
        Assert.True(pedido.Processar().Sucesso);
        Assert.Equal(StatusPedido.Processado, pedido.Status);

        var repo = new PedidoRepositorioFake();
        repo.Seed(pedido);

        var cache = new PedidoCacheFake();
        var handler = new AlterarPedidoHandler(repo, cache, NullLogger<AlterarPedidoHandler>.Instance);

        var cmd = new AlterarPedidoComando(
            PedidoId: pedido.Id,
            Itens: new List<AlterarPedidoItemComando>
            {
                new(Guid.NewGuid(), "Produto", 10m, 1)
            });

        var resultado = await handler.Handle(cmd, CancellationToken.None);

        Assert.False(resultado.Sucesso);
        Assert.Contains(resultado.Erros, e => e.Codigo == "pedido.nao_pode_alterar");
        Assert.DoesNotContain(cache.InvalidacoesPorId, id => id == pedido.Id);
    }
}
