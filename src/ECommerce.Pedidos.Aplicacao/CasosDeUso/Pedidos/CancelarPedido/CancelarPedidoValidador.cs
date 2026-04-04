using FluentValidation;

namespace ECommerce.Pedidos.Aplicacao.CasosDeUso.Pedidos.CancelarPedido;

public sealed class CancelarPedidoValidador : AbstractValidator<CancelarPedidoComando>
{
    public CancelarPedidoValidador()
    {
        RuleFor(c => c.PedidoId)
            .NotEmpty()
            .WithErrorCode("pedido.id_invalido")
            .WithMessage("Id do pedido é obrigatório.");
    }
}
