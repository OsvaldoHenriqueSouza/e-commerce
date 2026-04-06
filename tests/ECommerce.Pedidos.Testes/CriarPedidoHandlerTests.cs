using ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.CriarPedido;
using ECommerce.Pedidos.Dominio.Enumeracoes;
using ECommerce.Pedidos.Testes.Fakes;
using Microsoft.Extensions.Logging.Abstractions;

namespace ECommerce.Pedidos.Testes;

public sealed class CriarPedidoHandlerTests
{
    [Fact]
    public async Task Deve_criar_pedido_quando_comando_for_valido()
    {
        var repo = new PedidoRepositorioFake();
        var handler = new CriarPedidoHandler(repo, NullLogger<CriarPedidoHandler>.Instance);

        var cmd = new CriarPedidoComando(
            CompradorId: Guid.NewGuid(),
            NomeComprador: "Fulano",
            Itens: new List<CriarPedidoItemComando>
            {
                new(Guid.NewGuid(), "Produto", 10m, 2)
            });

        var resultado = await handler.Handle(cmd, CancellationToken.None);

        Assert.True(resultado.Sucesso);
        Assert.NotNull(resultado.Valor);
        Assert.Equal(StatusPedido.Iniciado, resultado.Valor!.Status);
        Assert.Equal(20m, resultado.Valor!.ValorTotal);
        Assert.Equal(1, repo.ChamadasCriar);
    }

    [Fact]
    public async Task Deve_retornar_falha_quando_item_for_invalido()
    {
        var repo = new PedidoRepositorioFake();
        var handler = new CriarPedidoHandler(repo, NullLogger<CriarPedidoHandler>.Instance);

        var cmd = new CriarPedidoComando(
            CompradorId: Guid.NewGuid(),
            NomeComprador: "Fulano",
            Itens: new List<CriarPedidoItemComando>
            {
                new(Guid.NewGuid(), "Produto", 10m, 0)
            });

        var resultado = await handler.Handle(cmd, CancellationToken.None);

        Assert.False(resultado.Sucesso);
        Assert.Contains(resultado.Erros, e => e.Codigo == "item_pedido.quantidade_invalida");
        Assert.Equal(0, repo.ChamadasCriar);
    }
}
