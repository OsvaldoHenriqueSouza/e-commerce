using ECommerce.Pedidos.Dominio.Enumeracoes;
using ECommerce.Pedidos.Dominio.Resultados;

namespace ECommerce.Pedidos.Dominio.Entidades;

public sealed class Pedido
{
    private readonly List<ItemPedido> _itens = new();

    private Pedido()
    {
        Id = Guid.Empty;
        Comprador = null!;
        Status = StatusPedido.Iniciado;
        DataCriacaoUtc = DateTimeOffset.UtcNow;
    }

    private Pedido(Guid id, Comprador comprador, StatusPedido status)
    {
        Id = id;
        Comprador = comprador;
        Status = status;
        DataCriacaoUtc = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }
    public Comprador Comprador { get; private set; }
    public StatusPedido Status { get; private set; }
    public DateTimeOffset DataCriacaoUtc { get; private set; }

    public IReadOnlyCollection<ItemPedido> Itens => _itens;

    public decimal ValorTotal => _itens.Sum(i => i.Subtotal);

    public static ResultadoDominio<Pedido> Criar(Guid id, Comprador comprador, IEnumerable<ItemPedido> itens)
    {
        if (id == Guid.Empty)
        {
            return ResultadoDominio<Pedido>.Falha("pedido.id_invalido", "Id do pedido é obrigatório.");
        }

        if (comprador is null)
        {
            return ResultadoDominio<Pedido>.Falha("pedido.comprador_obrigatorio", "Comprador é obrigatório.");
        }

        if (itens is null)
        {
            return ResultadoDominio<Pedido>.Falha("pedido.itens_obrigatorios", "Itens do pedido são obrigatórios.");
        }

        var listaItens = itens.ToList();

        if (listaItens.Count == 0)
        {
            return ResultadoDominio<Pedido>.Falha("pedido.sem_itens", "Pedido deve ter pelo menos um produto.");
        }

        if (listaItens.Any(i => i is null))
        {
            return ResultadoDominio<Pedido>.Falha("pedido.item_invalido", "Lista de itens contém um item inválido.");
        }

        var pedido = new Pedido(id, comprador, StatusPedido.Iniciado);
        pedido._itens.AddRange(listaItens);

        return ResultadoDominio<Pedido>.Ok(pedido);
    }

    public ResultadoDominio AlterarItens(IEnumerable<ItemPedido> novosItens)
    {
        if (Status != StatusPedido.Iniciado)
        {
            return ResultadoDominio.Falha("pedido.nao_pode_alterar", "Apenas pedidos iniciados (não processados) podem ser alterados.");
        }

        if (novosItens is null)
        {
            return ResultadoDominio.Falha("pedido.itens_obrigatorios", "Itens do pedido são obrigatórios.");
        }

        var lista = novosItens.ToList();

        if (lista.Count == 0)
        {
            return ResultadoDominio.Falha("pedido.sem_itens", "Pedido deve ter pelo menos um produto.");
        }

        if (lista.Any(i => i is null))
        {
            return ResultadoDominio.Falha("pedido.item_invalido", "Lista de itens contém um item inválido.");
        }

        _itens.Clear();
        _itens.AddRange(lista);

        return ResultadoDominio.Ok();
    }

    public ResultadoDominio Processar()
    {
        if (Status != StatusPedido.Iniciado)
        {
            return ResultadoDominio.Falha("pedido.transicao_invalida", "Apenas pedidos iniciados podem ser processados.");
        }

        Status = StatusPedido.Processado;
        return ResultadoDominio.Ok();
    }

    public ResultadoDominio Enviar()
    {
        if (Status != StatusPedido.Processado)
        {
            return ResultadoDominio.Falha("pedido.transicao_invalida", "Apenas pedidos processados podem ser enviados.");
        }

        Status = StatusPedido.Enviado;
        return ResultadoDominio.Ok();
    }

    public ResultadoDominio Cancelar()
    {
        if (Status != StatusPedido.Iniciado && Status != StatusPedido.Processado)
        {
            return ResultadoDominio.Falha("pedido.transicao_invalida", "Apenas pedidos iniciados ou processados podem ser cancelados.");
        }

        Status = StatusPedido.Cancelado;
        return ResultadoDominio.Ok();
    }
}
