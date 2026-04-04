using FluentValidation;

namespace ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.CriarPedido;

public sealed class CriarPedidoValidador : AbstractValidator<CriarPedidoComando>
{
    public CriarPedidoValidador()
    {
        RuleFor(c => c.CompradorId)
            .NotEmpty()
            .WithErrorCode("comprador.id_invalido")
            .WithMessage("Id do comprador é obrigatório.");

        RuleFor(c => c.NomeComprador)
            .NotEmpty()
            .WithErrorCode("comprador.nome_obrigatorio")
            .WithMessage("Nome do comprador é obrigatório.");

        RuleFor(c => c.Itens)
            .NotNull()
            .WithErrorCode("pedido.itens_obrigatorios")
            .WithMessage("Itens do pedido são obrigatórios.");

        RuleFor(c => c.Itens)
            .Must(i => i is { Count: > 0 })
            .WithErrorCode("pedido.sem_itens")
            .WithMessage("Pedido deve ter pelo menos um produto.");

        RuleForEach(c => c.Itens)
            .SetValidator(new CriarPedidoItemValidador());
    }
}

public sealed class CriarPedidoItemValidador : AbstractValidator<CriarPedidoItemComando>
{
    public CriarPedidoItemValidador()
    {
        RuleFor(i => i.ProdutoId)
            .NotEmpty()
            .WithErrorCode("item_pedido.produto_id_invalido")
            .WithMessage("ProdutoId é obrigatório.");

        RuleFor(i => i.NomeProduto)
            .NotEmpty()
            .WithErrorCode("item_pedido.nome_produto_obrigatorio")
            .WithMessage("Nome do produto é obrigatório.");

        RuleFor(i => i.PrecoUnitario)
            .GreaterThan(0)
            .WithErrorCode("item_pedido.preco_unitario_invalido")
            .WithMessage("Preço unitário deve ser maior que zero.");

        RuleFor(i => i.Quantidade)
            .GreaterThan(0)
            .WithErrorCode("item_pedido.quantidade_invalida")
            .WithMessage("Quantidade deve ser maior que zero.");
    }
}
